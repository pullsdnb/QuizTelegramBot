using Microsoft.EntityFrameworkCore;
using QuizTelegramBot.Entities;

namespace QuizTelegramBot.Repository
{
    public class QuizRepository : IQuizRepository
    {
        private readonly QuizDbContext _dbContext;
        public QuizRepository(QuizDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<QuizEntity> GetAllQuizzesWithQuestions()
        {
            return _dbContext.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Options)
                .ToList();
        }

        public QuizEntity? GetQuizByIdWithQuestions(int quizId)
        {
            return _dbContext.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Options)
                .FirstOrDefault(q => q.Id == quizId);
        }
    }
}
