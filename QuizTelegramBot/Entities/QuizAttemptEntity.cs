using System.ComponentModel.DataAnnotations;

namespace QuizTelegramBot.Entities
{
    public class QuizAttemptEntity
    {
        [Key]
        public int Id { get; set; }
        public QuizEntity Quiz { get; set; }
        public double Score { get; set; }
        public DateTime AttemptDate { get; set; }
    }
}
