using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Entities
{
    public class QuizEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<QuestionEntity> Questions { get; set; } = new();

        public List<IMessage> GetQuizMessages()
        {
            return new List<IMessage>
            {
                new TextMessage($"Викторина: {Title}\nКоличество вопросов: {Questions.Count}"),
                new KeyboardMessage(Keyboard.StartQuiz)
            };
        }
    }
}
