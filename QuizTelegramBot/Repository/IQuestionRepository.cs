using QuizTelegramBot.Models;

namespace QuizTelegramBot.Repository
{
    public interface IQuestionRepository
    {
        List<Question> GetAllQuestions();
        List<Question> GetQuestionsForQuiz(int quizId);
    }
}
