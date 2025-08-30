using Microsoft.EntityFrameworkCore;

namespace QuizTelegramBot.Models
{
    public class QuizDbContext : DbContext
    {
        public DbSet<UserData> Users { get; set; }
        public DbSet<QuestionEntity> Questions { get; set; }
        public DbSet<PollOptionEntity> PollOptions { get; set; }
        public DbSet<QuizEntity> Quizzes { get; set; }
        public QuizDbContext(DbContextOptions<QuizDbContext> options) : base(options) { }
    }

    public class QuizEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<QuestionEntity> Questions { get; set; } = new();
    }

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

    public class PollOptionEntity
    {
        public int Id { get; set; }
        public int QuestionEntityId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public QuestionEntity? Question { get; set; }
    }
}
