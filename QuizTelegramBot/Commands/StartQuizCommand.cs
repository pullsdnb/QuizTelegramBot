using QuizTelegramBot.Entities;
using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Commands
{
    public class StartQuizCommand : Command
    {
        public override List<IMessage> Execute(UserData user)
        {
            user.CurrentQuestionIndex = 0;
            user.InTestMode = true;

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
