namespace QuizTelegramBot
{
    internal abstract class Question
    {
        public string QuestionText { get; }
        protected Question(string questionText)
        {
            QuestionText = questionText;
        }
        //public abstract bool IsCorrect(TAnswer userAnswer);
    }
}
