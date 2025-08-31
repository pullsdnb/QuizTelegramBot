using QuizTelegramBot.Commands;
using QuizTelegramBot.Entities;

namespace QuizTelegramBot.Messages
{
    internal static class MessageHandler
    {
        public static List<IMessage> HandleActiveCommand(UserData user)
        {
            if (user.CurrentCommand != null)
            {
                var res = user.CurrentCommand.Execute(user);
                user.CurrentCommand = null;
                return res;
            }
            return [];
        }

        public static List<IMessage> HandleNewCommand(UserData user, string message)
        {
            try
            {
                user.CurrentCommand = CommandFactory.CreateCommand(message);
            }
            catch (ArgumentException ex)
            {
                return [new TextMessage("Нераспознанная команда")];
            }

            return HandleActiveCommand(user);
        }

        public static List<IMessage> HandleQuizCompletion(UserData user)
        {
            int totalQuestions = user.CurrentQuiz.Questions.Count;
            int correctAnswers = user.CorrectAnswersCount;
            double score = (double)correctAnswers / totalQuestions * 100;

            var attempt = new QuizAttemptEntity
            {
                Quiz = user.CurrentQuiz,
                Score = score,
                AttemptDate = DateTime.UtcNow
            };
            user.Statistics.Attempts.Add(attempt);
            user.Statistics.TotalGames++;
            user.Statistics.LastAttemptScore = score;
            user.Statistics.AverageScore = user.Statistics.Attempts.Count > 0
                ? user.Statistics.Attempts.Average(a => a.Score)
                : 0;
            Program.DbContext.SaveChanges();

            user.CurrentQuestionIndex = 0;
            user.InTestMode = false;
            user.CorrectAnswersCount = 0;

            return 
            [
                new TextMessage($"Поздравляем, Вы прошли викторину! Ваш результат: {score:F2}%"),
                new KeyboardMessage(Keyboard.MainMenu)
            ];
        }
    }
}
