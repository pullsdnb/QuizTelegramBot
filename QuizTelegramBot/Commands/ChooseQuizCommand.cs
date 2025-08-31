using QuizTelegramBot.Entities;
using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Commands
{
    public class ChooseQuizCommand : Command
    {
        private readonly int _quizId;
        public ChooseQuizCommand(int quizId)
        {
            _quizId = quizId;
        }
        public override List<IMessage> Execute(UserData user)
        {
            var quiz = Program.QuizRepository.GetQuizByIdWithQuestions(_quizId);
            if (quiz == null)
            {
                return
                [
                    new TextMessage("Викторина не найдена."), 
                    new KeyboardMessage(Keyboard.MainMenu) 
                ];
            }
            user.CurrentQuiz = quiz;
            return user.CurrentQuiz.GetQuizMessages();
        }
    }
}
