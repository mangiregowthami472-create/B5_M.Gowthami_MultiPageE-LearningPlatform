using AutoMapper;
using AutoMapper.QueryableExtensions;
using ELearningPlatform.Common;
using ELearningPlatform.Data;
using ELearningPlatform.Dtos;
using ELearningPlatform.Entities;
using ELearningPlatform.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELearningPlatform.Controllers;

[ApiController]
[Route("api/quizzes")]
public sealed class QuizzesController(ElearningDbContext db, IMapper mapper, IQuizAttemptService quizAttemptService) : ControllerBase
{
    [HttpGet("{courseId:int}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<QuizDto>>>> GetByCourse([FromRoute] int courseId, CancellationToken cancellationToken)
    {
        var courseExists = await db.Courses.AsNoTracking().AnyAsync(c => c.CourseId == courseId, cancellationToken);
        if (!courseExists)
        {
            return NotFound(new ApiError("Course not found."));
        }

        var quizzes = await db.Quizzes
            .AsNoTracking()
            .Where(q => q.CourseId == courseId)
            .OrderBy(q => q.QuizId)
            .ProjectTo<QuizDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return Ok(new ApiResponse<IReadOnlyList<QuizDto>>(quizzes));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<QuizDto>>> Create([FromBody] QuizCreateRequestDto request, CancellationToken cancellationToken)
    {
        var courseExists = await db.Courses.AsNoTracking().AnyAsync(c => c.CourseId == request.CourseId, cancellationToken);
        if (!courseExists)
        {
            return BadRequest(new ApiError("CourseId is invalid."));
        }

        var quiz = new Quiz
        {
            CourseId = request.CourseId,
            Title = request.Title.Trim()
        };

        db.Quizzes.Add(quiz);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetQuestions), new { quizId = quiz.QuizId }, new ApiResponse<QuizDto>(mapper.Map<QuizDto>(quiz)));
    }

    [HttpGet("{quizId:int}/questions")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<QuestionDto>>>> GetQuestions([FromRoute] int quizId, CancellationToken cancellationToken)
    {
        var quizExists = await db.Quizzes.AsNoTracking().AnyAsync(q => q.QuizId == quizId, cancellationToken);
        if (!quizExists)
        {
            return NotFound(new ApiError("Quiz not found."));
        }

        var questions = await db.Questions
            .AsNoTracking()
            .Where(q => q.QuizId == quizId)
            .OrderBy(q => q.QuestionId)
            .ProjectTo<QuestionDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return Ok(new ApiResponse<IReadOnlyList<QuestionDto>>(questions));
    }

    [HttpPost("{quizId:int}/submit")]
    public async Task<ActionResult<ApiResponse<QuizSubmitResponseDto>>> Submit([FromRoute] int quizId, [FromBody] QuizSubmitRequestDto request, CancellationToken cancellationToken)
    {
        var (result, errorStatusCode, error) = await quizAttemptService.SubmitAsync(quizId, request, cancellationToken);
        if (result is null)
        {
            if (errorStatusCode == StatusCodes.Status400BadRequest)
            {
                return BadRequest(new ApiError(error ?? "Invalid request."));
            }

            return NotFound(new ApiError(error ?? "Not found."));
        }

        var dto = new QuizSubmitResponseDto(result.ResultId, result.UserId, result.QuizId, result.Score, result.AttemptDate);
        return Ok(new ApiResponse<QuizSubmitResponseDto>(dto));
    }
}
