namespace QuizTelegramBot
{
    internal class PollQuestion : Question
    {
        public List<string> Options { get; }
        public int CorrectOptionId { get; }
        public PollQuestion(string questionText, List<string> options, int correctOptionId)
            : base(questionText)
        {
            Options = options;
            CorrectOptionId = correctOptionId;
        }
        public bool IsCorrect(int userAnswer)
        {
            return userAnswer == CorrectOptionId;
        }
    }
}
