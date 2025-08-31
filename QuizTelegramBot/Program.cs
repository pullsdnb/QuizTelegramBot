using System.Collections.Concurrent;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QuizTelegramBot.Entities;
using QuizTelegramBot.Repository;

namespace QuizTelegramBot
{
    internal class Program
    {
        public static ConcurrentDictionary<long, UserData> botUsers = new();
        public static QuizDbContext DbContext;
        public static IQuizRepository QuizRepository;
        public static IQuestionRepository QuestionRepository;

        static async Task Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            string botToken = config["BotToken"] ?? throw new Exception("BotToken not found in appsettings.json");
            string dbConn = config["DbConnectionString"] ?? "Data Source=quizbot.db";

            var optionsBuilder = new DbContextOptionsBuilder<QuizDbContext>();
            optionsBuilder.UseSqlServer(dbConn);
            DbContext = new QuizDbContext(optionsBuilder.Options);
            DbContext.Database.EnsureCreated();

            QuizRepository = new QuizRepository(DbContext);
            QuestionRepository = new QuestionRepository(DbContext);

            var botClient = new TelegramBotClient(botToken);
            var me = await botClient.GetMe();
            Console.WriteLine($"Bot {me.Username} is up and running.");

            var handler = new UpdateHandler(botClient, QuizRepository, QuestionRepository);
            using var cts = new CancellationTokenSource();
            botClient.StartReceiving(
                handler.HandleUpdateAsync,
                handler.HandleErrorAsync,
                new ReceiverOptions { AllowedUpdates = [UpdateType.Message, UpdateType.PollAnswer, UpdateType.CallbackQuery] },
                cancellationToken: cts.Token
            );

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            cts.Cancel();
        }
    }

}
