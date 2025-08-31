using QuizTelegramBot.Entities;

namespace QuizTelegramBot.Repository
{
    public interface IQuizRepository
    {
        List<QuizEntity> GetAllQuizzesWithQuestions();
        QuizEntity? GetQuizByIdWithQuestions(int quizId);
    }
}
