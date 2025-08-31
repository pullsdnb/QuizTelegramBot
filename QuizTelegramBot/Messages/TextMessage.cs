using QuizTelegramBot.Entities;
using Telegram.Bot;

namespace QuizTelegramBot.Messages
{
    public class TextMessage : IMessage
    {
        private readonly string _text;
        public TextMessage(string text)
        {
            _text = text;
        }
        public async Task Send(ITelegramBotClient bot, UserData user)
        {
            await bot.SendMessage(user.ChatId, _text);
        }
    }
}
