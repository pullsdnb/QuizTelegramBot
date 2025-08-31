using QuizTelegramBot.Entities;
using QuizTelegramBot.Messages;

namespace QuizTelegramBot.Commands
{
    public class QuizPageCommand : Command
    {
        private int page;
        public QuizPageCommand(int page)
        {
            this.page = page;
        }

        public override List<IMessage> Execute(UserData user)
        {
            user.QuizPage = page;
            return
            [
                new TextMessage("Выберите викторину:"),
                GetQuizPage(user.ChatId, page, CancellationToken.None)
            ];
        }

        private IMessage GetQuizPage(long chatId, int page, CancellationToken cancellationToken)
        {
            const int pageSize = 4;
            var quizzes = Program.DbContext.Quizzes.ToList();
            int totalPages = (int)Math.Ceiling(quizzes.Count / (double)pageSize);
            page = Math.Max(0, Math.Min(page, totalPages - 1));
            var pageQuizzes = quizzes.Skip(page * pageSize).Take(pageSize).ToList();

            var buttons = pageQuizzes
                .Select(q => new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton(q.Title) { CallbackData = $"/choosequiz_{q.Id}" })
                .ToList();

            var navButtons = new List<Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton>();
            if (page > 0)
                navButtons.Add(new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton("Prev page") { CallbackData = $"/quizpage_{page - 1}" });
            if (page < totalPages - 1)
                navButtons.Add(new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton("Next page") { CallbackData = $"/quizpage_{page + 1}" });

            var keyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(
                buttons.Select(b => new[] { b }).Concat(navButtons.Count > 0 ? [navButtons.ToArray()] : Array.Empty<Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton[]>())
            );

            return new KeyboardMessage(keyboard);
        }
    }
}
