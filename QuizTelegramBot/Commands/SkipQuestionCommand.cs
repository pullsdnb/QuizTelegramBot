using QuizTelegramBot.Entities;
using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Commands
{
    public class SkipQuestionCommand : Command
    {
        public override List<IMessage> Execute(UserData user)
        {
            user.CurrentQuestionIndex++;

            if (user.CurrentQuiz != null && user.CurrentQuestionIndex >= user.CurrentQuiz.Questions.Count)
            {
                return MessageHandler.HandleQuizCompletion(user);
            }

            if (user.CurrentQuestion != null)
            {
                return user.CurrentQuestion.GetQuestionMessages();
            }
            else
            {
                return
                [
                    new TextMessage("Вопрос не найден!"),
                    new KeyboardMessage(Keyboard.MainMenu)
                ];
            }
        }
    }
}
