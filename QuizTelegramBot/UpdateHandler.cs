using System.Collections.Concurrent;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace QuizTelegramBot
{
    internal class UpdateHandler : IUpdateHandler
    {
        static readonly List<Question> MixedTest = new List<Question> 
        {
            new TextQuestion("What is the capital of France?", "Paris"),
            new PollQuestion("2 + 2 = ?", ["3", "4", "5", "6"], 1),
            new TextQuestion("What color is the sky on a clear day?", "Blue"),
            new PollQuestion("Which is a fruit?", ["Carrot", "Potato", "Apple", "Broccoli"], 2)
        };

        static ConcurrentDictionary<long, UserData> botUsers = new();

        public UpdateHandler(TelegramBotClient botClient)
        {
            BotClient = botClient;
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

            if (update.Type == UpdateType.PollAnswer && update.PollAnswer != null)
            {
                var pollId = update.PollAnswer.PollId;
                if (MixedTest[user.CurrentQuestionIndex] is PollQuestion pollQuestion)
                {
                    int selected = update.PollAnswer.OptionIds[0];
                    if (pollQuestion.IsCorrect(selected))
                    {
                        user.CurrentQuestionIndex++;
                        if (user.CurrentQuestionIndex < MixedTest.Count)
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

                if (text.Trim().Equals("/start-test", StringComparison.OrdinalIgnoreCase))
                {
                    user.CurrentQuestionIndex = 0;
                    user.InTestMode = true;
                    await SendNextTestQuestion(botClient, user.ChatId, 0, cancellationToken);
                    return;
                }

                if (user.InTestMode)
                {
                    if (MixedTest[user.CurrentQuestionIndex] is TextQuestion textQuestion)
                    {
                        if (textQuestion.IsCorrect(text))
                        {
                            user.CurrentQuestionIndex++;
                            if (user.CurrentQuestionIndex < MixedTest.Count)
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
        }

        private async Task SendNextTestQuestion(ITelegramBotClient botClient, long chatId, int qIndex, CancellationToken cancellationToken, bool resendPoll = false)
        {
            var question = MixedTest[qIndex];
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
