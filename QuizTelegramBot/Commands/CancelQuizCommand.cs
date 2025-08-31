using QuizTelegramBot.Entities;
using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Commands
{
    public class CancelQuizCommand : Command
    {
        public override List<IMessage> Execute(UserData user)
        {
            user.CurrentQuestionIndex = 0;
            user.InTestMode = false;

            var messages = new List<IMessage>
            {
                new TextMessage("Викторина досрочно завершена.")
            };
            messages.AddRange(MessageHandler.HandleQuizCompletion(user));

            return messages;
        }
    }
}
