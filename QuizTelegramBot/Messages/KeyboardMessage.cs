using QuizTelegramBot.Entities;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

namespace QuizTelegramBot.Messages
{
    public class KeyboardMessage(InlineKeyboardMarkup keyboardMarkup) : IMessage
    {
        private readonly InlineKeyboardMarkup keyboardMarkup = keyboardMarkup;
        public async Task Send(ITelegramBotClient bot, UserData user)
        {
            await bot.SendMessage(
                    chatId: user.ChatId,
                    text: "Выберите команду:",
                    replyMarkup: keyboardMarkup);
        }
    }
}
