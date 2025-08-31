using QuizTelegramBot.Entities;
using Telegram.Bot;

namespace QuizTelegramBot.Messages
{
    public interface IMessage
    {
        public Task Send(ITelegramBotClient bot, UserData user);
    }
}
