namespace QuizTelegramBot
{
    internal class UserData
    {
        public long ChatId { get; set; }

        public string UserName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int CurrentQuestionIndex { get; set; }

        public bool InTestMode { get; set; }

        public UserData(long chatId, string userName, string firstName, string lastname)
        {
            ChatId = chatId;
            UserName = userName;
            FirstName = firstName;
            LastName = lastname;
        }
    }
}
