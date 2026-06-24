using ELearningPlatform.Data;
using ELearningPlatform.Dtos;
using ELearningPlatform.Entities;
using Microsoft.EntityFrameworkCore;

namespace ELearningPlatform.Services;

public interface IQuizAttemptService
{
    Task<(Result? Result, int? ErrorStatusCode, string? Error)> SubmitAsync(int quizId, QuizSubmitRequestDto request, CancellationToken cancellationToken);
}

public sealed class QuizAttemptService(ElearningDbContext db) : IQuizAttemptService
{
    public async Task<(Result? Result, int? ErrorStatusCode, string? Error)> SubmitAsync(int quizId, QuizSubmitRequestDto request, CancellationToken cancellationToken)
    {
        if (quizId <= 0)
        {
            return (null, StatusCodes.Status400BadRequest, "Invalid quizId.");
        }

        if (request.Answers.Count == 0)
        {
            return (null, StatusCodes.Status400BadRequest, "Answers are required.");
        }

        var userExists = await db.Users.AsNoTracking().AnyAsync(u => u.UserId == request.UserId, cancellationToken);
        if (!userExists)
        {
            return (null, StatusCodes.Status404NotFound, "User not found.");
        }

        var quiz = await db.Quizzes
            .Include(q => q.Questions)
            .FirstOrDefaultAsync(q => q.QuizId == quizId, cancellationToken);

        if (quiz is null)
        {
            return (null, StatusCodes.Status404NotFound, "Quiz not found.");
        }

        var answersByQuestionId = request.Answers
            .GroupBy(a => a.QuestionId)
            .ToDictionary(g => g.Key, g => g.Last().SelectedAnswer);

        var score = 0;
        foreach (var question in quiz.Questions)
        {
            if (!answersByQuestionId.TryGetValue(question.QuestionId, out var selected))
            {
                continue;
            }

            if (string.Equals(selected, question.CorrectAnswer, StringComparison.OrdinalIgnoreCase))
            {
                score++;
            }
        }

        var result = new Result
        {
            UserId = request.UserId,
            QuizId = quiz.QuizId,
            Score = score,
            AttemptDate = DateTime.UtcNow
        };

        db.Results.Add(result);
        await db.SaveChangesAsync(cancellationToken);

        return (result, null, null);
    }
}
