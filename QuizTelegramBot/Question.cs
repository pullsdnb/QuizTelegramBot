namespace QuizTelegramBot
{
    public abstract class Question
    {
        public string QuestionText { get; }
        protected Question(string questionText)
        {
            QuestionText = questionText;
        }
    }
}
