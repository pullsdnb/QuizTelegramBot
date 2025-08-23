using System.Collections.Concurrent;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;

namespace QuizTelegramBot
{
    internal class Program
    {
        public static ConcurrentDictionary<long, UserData> botUsers = new();        

        static async Task Main(string[] args)
        {
            var botClient = new TelegramBotClient("5725109342:AAHY34fV0-wW4JWG7CcuFzxWhu9QmIfYGVM");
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
