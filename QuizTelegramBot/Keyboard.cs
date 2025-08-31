using Telegram.Bot.Types.ReplyMarkups;

namespace QuizTelegramBot
{
    public static class Keyboard
    {
        public static InlineKeyboardMarkup MainMenu { get; set; } = new([
            [InlineKeyboardButton.WithCallbackData("Выбрать викторину", "/quizpage_0")],
            [InlineKeyboardButton.WithCallbackData("Статистика", "/statistics")],
            [InlineKeyboardButton.WithCallbackData("Справка", "/help")],
        ]);

        public static InlineKeyboardMarkup QuizInProgress { get; set; } = new([
            [InlineKeyboardButton.WithCallbackData("Пропустить вопрос", "/skip_question")],
            [InlineKeyboardButton.WithCallbackData("Завершить викторину", "/cancel_quiz")]
        ]);

        public static InlineKeyboardMarkup StartQuiz { get; set; } = new([
            [InlineKeyboardButton.WithCallbackData("Начать викторину", "/start_quiz")],
            [InlineKeyboardButton.WithCallbackData("Главное меню", "/start")]
        ]);
    }
}
