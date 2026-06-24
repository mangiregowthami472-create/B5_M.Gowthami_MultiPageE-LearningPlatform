using AutoMapper;
using ELearningPlatform.Common;
using ELearningPlatform.Data;
using ELearningPlatform.Dtos;
using ELearningPlatform.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELearningPlatform.Controllers;

[ApiController]
[Route("api/questions")]
public sealed class QuestionsController(ElearningDbContext db, IMapper mapper) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ApiResponse<QuestionDto>>> Create([FromBody] QuestionCreateRequestDto request, CancellationToken cancellationToken)
    {
        var quizExists = await db.Quizzes.AsNoTracking().AnyAsync(q => q.QuizId == request.QuizId, cancellationToken);
        if (!quizExists)
        {
            return BadRequest(new ApiError("QuizId is invalid."));
        }

        var question = new Question
        {
            QuizId = request.QuizId,
            QuestionText = request.QuestionText.Trim(),
            OptionA = request.OptionA.Trim(),
            OptionB = request.OptionB.Trim(),
            OptionC = request.OptionC.Trim(),
            OptionD = request.OptionD.Trim(),
            CorrectAnswer = request.CorrectAnswer.Trim().ToUpperInvariant()
        };

        db.Questions.Add(question);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            actionName: nameof(QuizzesController.GetQuestions),
            controllerName: "Quizzes",
            routeValues: new { quizId = question.QuizId },
            value: new ApiResponse<QuestionDto>(mapper.Map<QuestionDto>(question)));
    }
}
