using QuizTelegramBot.Entities;
using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Commands
{
    public class HelpCommand : Command
    {
        public override List<IMessage> Execute(UserData user)
        {
            return
            [
                new TextMessage(HelpText),
                new KeyboardMessage(Keyboard.MainMenu)
            ];
        }

        private const string HelpText = "Доступные команды:\n" +
            "/start - Начать взаимодействие с ботом\n" +
            "/help - Справка о доступных командах бота";
    }
}
