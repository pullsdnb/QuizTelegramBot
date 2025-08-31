using QuizTelegramBot.Entities;
using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Commands
{
    public class StartCommand : Command
    {
        public override List<IMessage> Execute(UserData user)
        {
            return 
            [
                new TextMessage("Добро пожаловать в QuizBot!"),
                new KeyboardMessage(Keyboard.MainMenu),
                new TextMessage("Или посмотрите список команд в /help")
            ];
        }
    }
}
