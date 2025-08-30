using System.Collections.Generic;

namespace QuizTelegramBot
{
    public interface IQuestionRepository
    {
        List<Question> GetAllQuestions();
        List<Question> GetQuestionsForQuiz(int quizId);
    }
}
