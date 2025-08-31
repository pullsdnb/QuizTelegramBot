namespace QuizTelegramBot.Entities
{
    public class PollOptionEntity
    {
        public int Id { get; set; }
        public int QuestionEntityId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public QuestionEntity? Question { get; set; }
    }
}
