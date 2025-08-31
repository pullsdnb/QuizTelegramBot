using QuizTelegramBot.Entities;
using QuizTelegramBot.Models;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace QuizTelegramBot.Messages
{
    internal class PollMessage : IMessage
    {
        private readonly PollQuestion pollQuestion;

        public PollMessage(PollQuestion pollQuestion)
        {
            this.pollQuestion = pollQuestion;
        }

        public async Task Send(ITelegramBotClient bot, UserData user)
        {
            var pollOptions = pollQuestion.Options.Select((optionText, index) => new InputPollOption(optionText)).ToList();

            await bot.SendPoll(
                chatId: user.ChatId,
                question: pollQuestion.QuestionText,
                options: pollOptions,
                type: PollType.Quiz,
                correctOptionId: pollQuestion.CorrectOptionId,
                isAnonymous: false
            );
        }
    }
}
