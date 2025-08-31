using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuizTelegramBot.Entities
{
    public class StatisticsEntity
    {
        [Key]
        public int Id { get; set; }
        public int TotalGames { get; set; }
        public double AverageScore { get; set; }
        public double LastAttemptScore { get; set; }
        public List<QuizAttemptEntity> Attempts { get; set; } = new();
        [ForeignKey(nameof(UserData))]
        public long UserDataId { get; set; } // Foreign key to UserData.ChatId
        public UserData UserData { get; set; } // Navigation property
    }
}
