namespace QuizTelegramBot.Commands
{
    internal static class CommandFactory
    {
        public static Command CreateCommand(string commandName)
        {
            if (commandName.StartsWith("/choosequiz_"))
            {
                if (int.TryParse(commandName["/choosequiz_".Length..], out int quizId))
                {
                    return new ChooseQuizCommand(quizId);                        
                }
            }
            if (commandName.StartsWith("/quizpage_"))
            {
                if (int.TryParse(commandName["/quizpage_".Length..], out int page))
                {
                    return new QuizPageCommand(page);                    
                }
            }

            return commandName switch
            {
                "/start" => new StartCommand(),                
                "/start_quiz" => new StartQuizCommand(),
                "/cancel_quiz" => new CancelQuizCommand(),
                "/skip_question" => new SkipQuestionCommand(),
                "/statistics" => new StatisticsCommand(),
                "/help" => new HelpCommand(),
                _ => throw new ArgumentException($"Команда {commandName} не поддерживается.")
            };
        }
    }
}
