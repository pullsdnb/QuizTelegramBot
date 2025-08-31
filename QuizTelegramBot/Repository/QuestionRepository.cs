using Microsoft.EntityFrameworkCore;
using QuizTelegramBot.Entities;
using QuizTelegramBot.Models;

namespace QuizTelegramBot.Repository
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly QuizDbContext _dbContext;
        public QuestionRepository(QuizDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Question> GetAllQuestions()
        {
            var dbQuestions = _dbContext.Questions.Include(q => q.Options).ToList();
            return dbQuestions.Select<QuestionEntity, Question>(q =>
            {
                if (q.Type == "Text")
                {
                    return new TextQuestion(q.Text, q.CorrectAnswer ?? "");
                }
                else if (q.Type == "Poll" && q.Options != null)
                {
                    var options = q.Options.Select(o => o.OptionText).ToList();
                    var correctOptionId = 0;
                    foreach (var option in q.Options)
                    {
                        correctOptionId++;
                        if (option.Id == q.CorrectOptionId) break;
                    }
                    return new PollQuestion(q.Text, options, correctOptionId);
                }
                return null;
            }).Where(q => q != null).ToList()!;
        }

        public List<Question> GetQuestionsForQuiz(int quizId)
        {
            var dbQuestions = _dbContext.Questions
                .Include(q => q.Options)
                .Where(q => q.QuizEntityId == quizId)
                .ToList();
            return dbQuestions.Select<QuestionEntity, Question>(q =>
            {
                if (q.Type == "Text")
                    return new TextQuestion(q.Text, q.CorrectAnswer ?? "");
                else if (q.Type == "Poll" && q.Options != null)
                {
                    var options = q.Options.Select(o => o.OptionText).ToList();
                    var correctOptionId = 0;
                    foreach (var option in q.Options)
                    {
                        correctOptionId++;
                        if (option.Id == q.CorrectOptionId) break;
                    }

                    return new PollQuestion(q.Text, options, correctOptionId);
                }                    
                return null;
            }).Where(q => q != null).ToList()!;
        }
    }
}
