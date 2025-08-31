using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Models
{
    internal class TextQuestion : Question
    {
        public string Answer { get; private set; }
        public TextQuestion(string questionText, string answer)
            : base(questionText)
        {
            Answer = answer;
        }

        public override List<IMessage> GetQuestionMessages()
        {
            return
            [
                new TextMessage($"Question: {QuestionText}"),
                new KeyboardMessage(Keyboard.QuizInProgress)
            ];
        }

        public bool IsCorrect(string userAnswer)
        {
            return string.Equals(userAnswer?.Trim(), Answer, StringComparison.OrdinalIgnoreCase);
        }
    }
}
