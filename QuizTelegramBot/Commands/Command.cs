using QuizTelegramBot.Entities;
using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Commands
{
    public abstract class Command
    {
        public abstract List<IMessage> Execute(UserData user);
    }
}
