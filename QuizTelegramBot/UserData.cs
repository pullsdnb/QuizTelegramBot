using System.ComponentModel.DataAnnotations;

namespace QuizTelegramBot
{
    public class UserData
    {
        [Key]
        public long ChatId { get; set; }

        public string UserName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int CurrentQuestionIndex { get; set; }

        public bool InTestMode { get; set; }

        public int? SelectedQuizId { get; set; } // Stores the selected quiz for the user
        public int QuizPage { get; set; } // Add to UserData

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
