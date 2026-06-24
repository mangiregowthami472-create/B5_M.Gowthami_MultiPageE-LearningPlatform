using ELearningPlatform.Common;
using ELearningPlatform.Data;
using ELearningPlatform.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELearningPlatform.Controllers;

[ApiController]
[Route("api/results")]
public sealed class ResultsController(ElearningDbContext db) : ControllerBase
{
    [HttpGet("{userId:int}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ResultDto>>>> GetByUser([FromRoute] int userId, CancellationToken cancellationToken)
    {
        var userExists = await db.Users.AsNoTracking().AnyAsync(u => u.UserId == userId, cancellationToken);
        if (!userExists)
        {
            return NotFound(new ApiError("User not found."));
        }

        var results = await db.Results
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .Include(r => r.Quiz)
            .OrderByDescending(r => r.AttemptDate)
            .Select(r => new ResultDto(
                r.ResultId,
                r.UserId,
                r.QuizId,
                r.Quiz!.Title,
                r.Score,
                r.AttemptDate))
            .ToListAsync(cancellationToken);

        return Ok(new ApiResponse<IReadOnlyList<ResultDto>>(results));
    }
}
