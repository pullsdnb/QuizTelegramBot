namespace QuizTelegramBot
{
    internal class TextQuestion : Question
    {
        private readonly string _answer;
        public TextQuestion(string questionText, string answer)
            : base(questionText)
        {
            _answer = answer;
        }
        public bool IsCorrect(string userAnswer)
        {
            return string.Equals(userAnswer?.Trim(), _answer, StringComparison.OrdinalIgnoreCase);
        }
    }
}
