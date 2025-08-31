using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Models
{
    public abstract class Question
    {
        public string QuestionText { get; }
        protected Question(string questionText)
        {
            QuestionText = questionText;
        }

        public abstract List<IMessage> GetQuestionMessages();
    }
}
