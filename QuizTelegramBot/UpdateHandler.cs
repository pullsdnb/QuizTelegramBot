using QuizTelegramBot.Entities;
using QuizTelegramBot.Messages;
using QuizTelegramBot.Models;
using QuizTelegramBot.Repository;
using Microsoft.EntityFrameworkCore;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace QuizTelegramBot
{
    internal class UpdateHandler : IUpdateHandler
    {
        public TelegramBotClient BotClient { get; }
        private readonly IQuizRepository _quizRepository;
        private readonly IQuestionRepository _questionRepository;
        private readonly QuizDbContext _dbContext;

        public UpdateHandler(TelegramBotClient botClient, IQuizRepository quizRepository, IQuestionRepository questionRepository)
        {
            BotClient = botClient;
            _quizRepository = quizRepository;
            _questionRepository = questionRepository;
            _dbContext = Program.DbContext;
        }

        public Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Error: {exception.Message}");
            return Task.CompletedTask;
        }

        public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            var user = await GetUserFromUpdateAsync(update);
            if (user is null)
                return;

            List<IMessage> messages = [];

            switch (update.Type)
            {
                case UpdateType.CallbackQuery:
                    messages = HandleCallbackQuery(update.CallbackQuery, user);
                    break;
                case UpdateType.Message:
                    if (update.Message is not null)
                        messages = await HandleMessageAsync(update.Message, user);
                    break;
                case UpdateType.PollAnswer:
                    if (update.PollAnswer is not null)
                        messages = HandlePollAnswer(update.PollAnswer, user);
                    break;
            }

            foreach (var message in messages)
                await message.Send(botClient, user);
        }

        private List<IMessage> HandleCallbackQuery(CallbackQuery callbackQuery, UserData user)
        {
            var message = callbackQuery.Data;
            message = message.Trim();

            if (user.CurrentCommand is not null)
                return MessageHandler.HandleActiveCommand(user);

            return MessageHandler.HandleNewCommand(user, message);
        }

        private async Task<List<IMessage>> HandleMessageAsync(Message message, UserData user)
        {
            var textMessage = message.Text;
            if (textMessage is not null)
            {
                if (user.InTestMode && user.CurrentQuestion is TextQuestion textQuestion)
                {
                    return await HandleTextAnswer(message, user);
                }

                if (user.CurrentCommand is not null)
                    return MessageHandler.HandleActiveCommand(user);

                return MessageHandler.HandleNewCommand(user, textMessage);
            }
            return new List<IMessage>
            {
                new TextMessage("Нераспознанная команда"),
                new KeyboardMessage(Keyboard.MainMenu)
            };
        }

        private async Task<List<IMessage>> HandleTextAnswer(Message message, UserData user)
        {
            var textMessage = message.Text;
            if (textMessage is null || user.CurrentQuestion is not TextQuestion textQuestion)
                return HandleUnknownQuestion();

            var messages = new List<IMessage>();

            if (user.CurrentQuestionIndex == 0)
            {
                user.CorrectAnswersCount = 0;
            }
            if (textQuestion.IsCorrect(textMessage))
            {
                user.CorrectAnswersCount++;
                messages.Add(new TextMessage("Правильно!"));
            }
            else
            { 
                messages.Add(new TextMessage($"Неправильно! Правильный ответ: {textQuestion.Answer}"));
            }

            user.CurrentQuestionIndex++;
            if (user.CurrentQuestionIndex < user.CurrentQuiz.Questions.Count)
            {
                messages.AddRange(user.CurrentQuestion.GetQuestionMessages());
            }
            else
            {
                messages.AddRange(MessageHandler.HandleQuizCompletion(user));                
            }
            return messages;
        }

        private List<IMessage> HandlePollAnswer(PollAnswer pollAnswer, UserData user)
        {
            var pollId = pollAnswer.PollId;
            if (user.CurrentQuestion is PollQuestion pollQuestion)
            {
                var messages = new List<IMessage>();

                if (user.CurrentQuestionIndex == 0)
                {
                    user.CorrectAnswersCount = 0;
                }

                int selected = pollAnswer.OptionIds[0];
                if (pollQuestion.IsCorrect(selected))
                {
                    user.CorrectAnswersCount++;
                    messages.Add(new TextMessage("Правильно!"));
                }
                else
                {
                    messages.Add(new TextMessage($"Неправильно! Правильный ответ: {pollQuestion.Options[pollQuestion.CorrectOptionId]}"));
                }

                user.CurrentQuestionIndex++;
                if (user.CurrentQuestionIndex < user.CurrentQuiz.Questions.Count)
                {
                    if (user.CurrentQuestion != null)
                        messages.AddRange(user.CurrentQuestion.GetQuestionMessages());
                    else
                        messages.AddRange(HandleUnknownQuestion());
                }
                else messages.AddRange(MessageHandler.HandleQuizCompletion(user));
                return messages;
            }
            return HandleUnknownQuestion();
        }

        private List<IMessage> HandleUnknownQuestion()
        {
            return new List<IMessage> {
                new TextMessage("Вопрос не найден!"),
                new KeyboardMessage(Keyboard.MainMenu)
            };
        }

        private async Task<UserData?> GetUserFromUpdateAsync(Update update)
        {
            long chatId = 0;
            string userName = "noname";
            string firstName = "";
            string lastName = "";

            switch (update.Type)
            {
                case UpdateType.CallbackQuery when update.CallbackQuery?.Message != null:
                    chatId = update.CallbackQuery.Message.Chat.Id;
                    userName = update.CallbackQuery.Message.Chat.Username ?? "noname";
                    firstName = update.CallbackQuery.Message.Chat.FirstName;
                    lastName = update.CallbackQuery.Message.Chat.LastName;
                    break;
                case UpdateType.Message when update.Message != null:
                    chatId = update.Message.Chat.Id;
                    userName = update.Message.Chat.Username ?? "noname";
                    firstName = update.Message.Chat.FirstName;
                    lastName = update.Message.Chat.LastName;
                    break;
                case UpdateType.PollAnswer when update.PollAnswer != null:
                    chatId = update.PollAnswer.User.Id;
                    userName = update.PollAnswer.User.Username ?? "noname";
                    firstName = update.PollAnswer.User.FirstName;
                    lastName = update.PollAnswer.User.LastName;
                    break;
                default:
                    return null;
            }

            var user = await _dbContext.Users
                .Include(u => u.Statistics)
                .ThenInclude(s => s.Attempts)
                .FirstOrDefaultAsync(u => u.ChatId == chatId);

            if (user == null)
            {
                user = new UserData(chatId, userName, firstName, lastName);
                user.Statistics.UserData = user;
                _dbContext.Users.Add(user);
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                bool updated = false;
                if (user.UserName != userName) { user.UserName = userName; updated = true; }
                if (user.FirstName != firstName) { user.FirstName = firstName; updated = true; }
                if (user.LastName != lastName) { user.LastName = lastName; updated = true; }
                if (updated) await _dbContext.SaveChangesAsync();
            }
            return user;
        }
    }
}
