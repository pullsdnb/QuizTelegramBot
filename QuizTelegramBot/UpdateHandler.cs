using System.Collections.Concurrent;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace QuizTelegramBot
{
    internal class UpdateHandler : IUpdateHandler
    {
        private readonly IQuestionRepository _questionRepository;
        private List<Question> _testQuestions = new();
        static ConcurrentDictionary<long, UserData> botUsers = new();

        public UpdateHandler(TelegramBotClient botClient)
        {
            BotClient = botClient;
            _questionRepository = new QuestionRepository(Program.DbContext);
            LoadQuestionsFromRepository();
        }

        private void LoadQuestionsFromRepository()
        {
            _testQuestions = _questionRepository.GetAllQuestions();
        }

        public TelegramBotClient BotClient { get; }

        public Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Error: {exception.Message}");
            return Task.CompletedTask;
        }

        public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            var user = GetUserFromUpdate(update);
            if (user is null)
                return;

            // Quiz selection command
            if (update.Type == UpdateType.Message && update.Message?.Text?.Trim().Equals("/select-quiz", StringComparison.OrdinalIgnoreCase) == true)
            {
                var quizzes = Program.DbContext.Quizzes.ToList();
                var quizList = string.Join("\n", quizzes.Select(q => $"{q.Id}: {q.Title}"));
                await botClient.SendMessage(
                    chatId: user.ChatId,
                    text: $"Available quizzes:\n{quizList}\nSend /choose-quiz <id> to select.",
                    cancellationToken: cancellationToken
                );
                return;
            }

            // Quiz choosing command
            if (update.Type == UpdateType.Message && update.Message?.Text?.StartsWith("/choose-quiz") == true)
            {
                var parts = update.Message.Text.Split(' ');
                if (parts.Length == 2 && int.TryParse(parts[1], out int quizId))
                {
                    var quiz = Program.DbContext.Quizzes.Find(quizId);
                    if (quiz != null)
                    {
                        user.SelectedQuizId = quizId;
                        await botClient.SendMessage(
                            chatId: user.ChatId,
                            text: $"Quiz '{quiz.Title}' selected. Send /start-test to begin.",
                            cancellationToken: cancellationToken
                        );
                    }
                    else
                    {
                        await botClient.SendMessage(
                            chatId: user.ChatId,
                            text: "Quiz not found.",
                            cancellationToken: cancellationToken
                        );
                    }
                }
                else
                {
                    await botClient.SendMessage(
                        chatId: user.ChatId,
                        text: "Invalid command. Usage: /choose-quiz <id>",
                        cancellationToken: cancellationToken
                    );
                }
                return;
            }

            // When starting test, load questions for selected quiz
            if (update.Type == UpdateType.Message && update.Message?.Text?.Trim().Equals("/start-test", StringComparison.OrdinalIgnoreCase) == true)
            {
                if (user.SelectedQuizId == null)
                {
                    await botClient.SendMessage(
                        chatId: user.ChatId,
                        text: "Please select a quiz first using /select-quiz.",
                        cancellationToken: cancellationToken
                    );
                    return;
                }
                _testQuestions = _questionRepository.GetQuestionsForQuiz(user.SelectedQuizId.Value);
                user.CurrentQuestionIndex = 0;
                user.InTestMode = true;
                await SendNextTestQuestion(botClient, user.ChatId, 0, cancellationToken);
                return;
            }

            if (update.Type == UpdateType.PollAnswer && update.PollAnswer != null)
            {
                var pollId = update.PollAnswer.PollId;
                if (_testQuestions[user.CurrentQuestionIndex] is PollQuestion pollQuestion)
                {
                    int selected = update.PollAnswer.OptionIds[0];
                    if (pollQuestion.IsCorrect(selected))
                    {
                        user.CurrentQuestionIndex++;
                        if (user.CurrentQuestionIndex < _testQuestions.Count)
                        {
                            await SendNextTestQuestion(botClient, user.ChatId, user.CurrentQuestionIndex, cancellationToken);
                        }
                        else
                        {
                            user.CurrentQuestionIndex = 0;
                            user.InTestMode = false;
                            await botClient.SendMessage(
                                chatId: user.ChatId,
                                text: "Congratulations! You finished the test.",
                                cancellationToken: cancellationToken
                            );
                        }
                    }
                    else
                    {
                        await botClient.SendMessage(
                            chatId: user.ChatId,
                            text: "Incorrect, try again!",
                            cancellationToken: cancellationToken
                        );
                        await SendNextTestQuestion(botClient, user.ChatId, user.CurrentQuestionIndex, cancellationToken, resendPoll: true);
                    }
                }
                return;
            }

            if (update.Type == UpdateType.Message && update.Message != null && update.Message.Text is not null)
            {
                var text = update.Message.Text;
                if (text.Trim().Equals("/cancel-test", StringComparison.OrdinalIgnoreCase))
                {
                    user.CurrentQuestionIndex = 0;
                    user.InTestMode = false;
                    await botClient.SendMessage(
                        chatId: user.ChatId,
                        text: "Test cancelled.",
                        cancellationToken: cancellationToken
                    );
                    return;
                }
                if (text.Trim().Equals("/skip-question", StringComparison.OrdinalIgnoreCase))
                {
                    user.CurrentQuestionIndex++;
                    await botClient.SendMessage(
                        chatId: user.ChatId,
                        text: "Question skipped.",
                        cancellationToken: cancellationToken
                    );
                    await SendNextTestQuestion(botClient, user.ChatId, user.CurrentQuestionIndex, cancellationToken);
                    return;
                }
                if (text.Trim().Equals("/start-test", StringComparison.OrdinalIgnoreCase))
                {
                    user.CurrentQuestionIndex = 0;
                    user.InTestMode = true;
                    await SendNextTestQuestion(botClient, user.ChatId, 0, cancellationToken);
                    return;
                }
                if (user.InTestMode)
                {
                    if (_testQuestions[user.CurrentQuestionIndex] is TextQuestion textQuestion)
                    {
                        if (textQuestion.IsCorrect(text))
                        {
                            user.CurrentQuestionIndex++;
                            if (user.CurrentQuestionIndex < _testQuestions.Count)
                            {
                                await botClient.SendMessage(
                                    chatId: user.ChatId,
                                    text: "Correct!",
                                    cancellationToken: cancellationToken
                                );
                                await SendNextTestQuestion(botClient, user.ChatId, user.CurrentQuestionIndex, cancellationToken);
                            }
                            else
                            {
                                user.CurrentQuestionIndex = 0;
                                user.InTestMode = false;
                                await botClient.SendMessage(
                                    chatId: user.ChatId,
                                    text: "Congratulations! You finished the test.",
                                    cancellationToken: cancellationToken
                                );
                            }
                        }
                        else
                        {
                            await botClient.SendMessage(
                                chatId: user.ChatId,
                                text: "Incorrect, try again!",
                                cancellationToken: cancellationToken
                            );
                        }
                        return;
                    }
                }
            }

            if (update.Type == UpdateType.CallbackQuery && update.CallbackQuery?.Data != null)
            {
                var data = update.CallbackQuery.Data;
                if (data.StartsWith("choosequiz_"))
                {
                    if (int.TryParse(data["choosequiz_".Length..], out int quizId))
                    {
                        var quiz = Program.DbContext.Quizzes.Find(quizId);
                        if (quiz != null)
                        {
                            user.SelectedQuizId = quizId;
                            await BotClient.SendMessage(
                                chatId: user.ChatId,
                                text: $"Quiz '{quiz.Title}' selected. Send /start-test to begin.",
                                cancellationToken: cancellationToken
                            );
                        }
                    }
                    return;
                }
                if (data.StartsWith("quizpage_"))
                {
                    if (int.TryParse(data["quizpage_".Length..], out int page))
                    {
                        user.QuizPage = page;
                        await SendQuizPage(user.ChatId, page, cancellationToken);
                    }
                    return;
                }
            }
        }

        private async Task SendNextTestQuestion(ITelegramBotClient botClient, long chatId, int qIndex, CancellationToken cancellationToken, bool resendPoll = false)
        {
            var question = _testQuestions[qIndex];
            if (question is TextQuestion textQuestion)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"Question: {textQuestion.QuestionText}",
                    cancellationToken: cancellationToken
                );
            }
            else if (question is PollQuestion pollQuestion)
            {
                var pollOptions = new List<InputPollOption>();
                foreach (var option in pollQuestion.Options)
                    pollOptions.Add(new InputPollOption(option));
                if (botClient is TelegramBotClient concreteClient)
                {
                    var pollMsg = await concreteClient.SendPoll(
                        chatId: chatId,
                        question: pollQuestion.QuestionText,
                        options: pollOptions,
                        type: PollType.Quiz,
                        correctOptionId: pollQuestion.CorrectOptionId,
                        isAnonymous: false,
                        cancellationToken: cancellationToken
                    );
                }
            }
        }

        private async Task SendQuizPage(long chatId, int page, CancellationToken cancellationToken)
        {
            const int pageSize = 4;
            var quizzes = Program.DbContext.Quizzes.ToList();
            int totalPages = (int)Math.Ceiling(quizzes.Count / (double)pageSize);
            page = Math.Max(0, Math.Min(page, totalPages - 1));
            var pageQuizzes = quizzes.Skip(page * pageSize).Take(pageSize).ToList();

            var buttons = pageQuizzes
                .Select(q => new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton(q.Title) { CallbackData = $"choosequiz_{q.Id}" })
                .ToList();

            var navButtons = new List<Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton>();
            if (page > 0)
                navButtons.Add(new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton("Prev page") { CallbackData = $"quizpage_{page - 1}" });
            if (page < totalPages - 1)
                navButtons.Add(new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton("Next page") { CallbackData = $"quizpage_{page + 1}" });

            var keyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(
                buttons.Select(b => new[] { b }).Concat(navButtons.Count > 0 ? new[] { navButtons.ToArray() } : Array.Empty<Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton[]>())
            );

            await BotClient.SendMessage(
                chatId: chatId,
                text: $"Select a quiz (page {page + 1}/{totalPages}):",
                replyMarkup: keyboard,
                cancellationToken: cancellationToken
            );
        }

        private UserData? GetUserFromUpdate(Update update)
        {
            switch (update.Type)
            {
                case UpdateType.CallbackQuery when update.CallbackQuery?.Message != null:
                {
                    var chatId = update.CallbackQuery.Message.Chat.Id;
                    var userName = update.CallbackQuery.Message.Chat.Username ?? "noname";
                    var firstName = update.CallbackQuery.Message.Chat.FirstName;
                    var lastName = update.CallbackQuery.Message.Chat.LastName;

                    return botUsers.GetOrAdd(chatId, id => new UserData(chatId, userName, firstName, lastName));
                }
                case UpdateType.Message when update.Message != null:
                {
                    var chatId = update.Message.Chat.Id;
                    var userName = update.Message.Chat.Username ?? "noname";
                    var firstName = update.Message.Chat.FirstName;
                    var lastName = update.Message.Chat.LastName;

                    return botUsers.GetOrAdd(chatId, id => new UserData(chatId, userName, firstName, lastName));
                }
                case UpdateType.PollAnswer when update.PollAnswer != null:
                {
                    var chatId = update.PollAnswer.User.Id;
                    var userName = update.PollAnswer.User.Username ?? "noname";
                    var firstName = update.PollAnswer.User.FirstName;
                    var lastName = update.PollAnswer.User.LastName;

                    return botUsers.GetOrAdd(chatId, id => new UserData(chatId, userName, firstName, lastName));                        
                }
                default:
                    return null;
            }
        }
    }
}
