using System.Collections.Concurrent;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
using Microsoft.Extensions.Configuration;

namespace QuizTelegramBot
{
    internal class Program
    {
        public static ConcurrentDictionary<long, UserData> botUsers = new();        

        static async Task Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            string botToken = config["BotToken"] ?? throw new Exception("BotToken not found in appsettings.json");

            var botClient = new TelegramBotClient(botToken);
            var me = await botClient.GetMe();
            Console.WriteLine($"Bot {me.Username} is up and running.");

            var handler = new UpdateHandler(botClient);
            using var cts = new CancellationTokenSource();
            botClient.StartReceiving(
                handler.HandleUpdateAsync,
                handler.HandleErrorAsync,
                new ReceiverOptions { AllowedUpdates = [UpdateType.Message, UpdateType.PollAnswer] },
                cancellationToken: cts.Token
            );

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            cts.Cancel();
        }        
    }
}
