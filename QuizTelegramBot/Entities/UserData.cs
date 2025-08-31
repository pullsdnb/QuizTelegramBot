using QuizTelegramBot.Commands;
using QuizTelegramBot.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuizTelegramBot.Entities
{
    public class UserData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // ChatId is NOT identity, use Telegram's value
        public long ChatId { get; set; }

        public string UserName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public StatisticsEntity Statistics { get; set; } = new StatisticsEntity(); // Navigation property

        // NotMapped properties for runtime state
        [NotMapped]
        public int CurrentQuestionIndex { get; set; }
        [NotMapped]
        public QuizEntity CurrentQuiz { get; set; }
        [NotMapped]
        public Question? CurrentQuestion
        {
            get
            {
                var questionEntity = CurrentQuiz?.Questions[CurrentQuestionIndex];
                if (questionEntity == null)
                    return null;

                if (questionEntity.Type == "Text")
                    return new TextQuestion(questionEntity.Text, questionEntity.CorrectAnswer ?? "");
                else if (questionEntity.Type == "Poll" && questionEntity.Options != null)
                {
                    var correctOptionId = 0;
                    foreach (var option in questionEntity.Options)
                    {
                        if (option.Id == questionEntity.CorrectOptionId) break;
                        correctOptionId++;
                    }
                    return new PollQuestion(questionEntity.Text, questionEntity.Options.Select(o => o.OptionText).ToList(), correctOptionId);
                }
                return null;
            }
        }
        [NotMapped]
        public bool InTestMode { get; set; }
        [NotMapped]
        public int QuizPage { get; set; }
        [NotMapped]
        public int CorrectAnswersCount { get; set; }
        [NotMapped]
        public Command CurrentCommand { get; set; }

        public UserData(long chatId, string userName, string firstName, string lastname)
        {
            ChatId = chatId;
            UserName = userName;
            FirstName = firstName;
            LastName = lastname;
        }
        public UserData() { }
    }
}
