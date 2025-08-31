using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Models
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

        public override List<IMessage> GetQuestionMessages()
        {
            return
            [
                new PollMessage(this),
                new KeyboardMessage(Keyboard.QuizInProgress)
            ];
        }
    }
}
