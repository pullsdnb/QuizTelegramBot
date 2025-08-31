using Microsoft.EntityFrameworkCore;

namespace QuizTelegramBot.Entities
{
    public class QuizDbContext : DbContext
    {
        public DbSet<UserData> Users { get; set; }
        public DbSet<QuestionEntity> Questions { get; set; }
        public DbSet<PollOptionEntity> PollOptions { get; set; }
        public DbSet<QuizEntity> Quizzes { get; set; }
        public DbSet<StatisticsEntity> Statistics { get; set; }
        public DbSet<QuizAttemptEntity> QuizAttempts { get; set; }
        public QuizDbContext(DbContextOptions<QuizDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserData>()
                .HasOne(u => u.Statistics)
                .WithOne(s => s.UserData)
                .HasForeignKey<StatisticsEntity>(s => s.UserDataId)
                .OnDelete(DeleteBehavior.Cascade);
            base.OnModelCreating(modelBuilder);
        }
    }
}
