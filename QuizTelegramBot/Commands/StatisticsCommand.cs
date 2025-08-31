using QuizTelegramBot.Entities;
using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Commands
{
    internal class StatisticsCommand : Command
    {
        public override List<IMessage> Execute(UserData user)
        {
            var stats = user.Statistics;
            var history = string.Join("\n", stats.Attempts.Select((a, i) => $"{i + 1}) {a.Quiz.Title} {a.AttemptDate:yyyy-MM-dd HH:mm}: {a.Score:F2}%"));
            return
            [
                new TextMessage($"Ваши текущие статистики:\n" +
                                $"- Всего сыграно игр: {stats.TotalGames}\n" +
                                $"- Средний балл за игру: {stats.AverageScore:F2}%\n" +
                                $"- Последний результат: {stats.LastAttemptScore:F2}%\n" +
                                $"- История попыток:\n{(string.IsNullOrWhiteSpace(history) ? "Нет данных" : history)}"),
                new KeyboardMessage(Keyboard.MainMenu)
            ];
        }
    }
}
