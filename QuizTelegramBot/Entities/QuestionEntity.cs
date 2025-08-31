namespace QuizTelegramBot.Entities
{
    public class QuestionEntity
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty; // "Text" or "Poll"
        public string Text { get; set; } = string.Empty;
        public string? CorrectAnswer { get; set; }
        public int? CorrectOptionId { get; set; }
        public List<PollOptionEntity>? Options { get; set; }
        public int QuizEntityId { get; set; }
        public QuizEntity? Quiz { get; set; }
    }
}
