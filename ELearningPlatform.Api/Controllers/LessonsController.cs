using AutoMapper;
using AutoMapper.QueryableExtensions;
using ELearningPlatform.Common;
using ELearningPlatform.Data;
using ELearningPlatform.Dtos;
using ELearningPlatform.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELearningPlatform.Controllers;

[ApiController]
public sealed class LessonsController(ElearningDbContext db, IMapper mapper) : ControllerBase
{
    [HttpGet("api/courses/{courseId:int}/lessons")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<LessonDto>>>> GetByCourse([FromRoute] int courseId, CancellationToken cancellationToken)
    {
        var courseExists = await db.Courses.AsNoTracking().AnyAsync(c => c.CourseId == courseId, cancellationToken);
        if (!courseExists)
        {
            return NotFound(new ApiError("Course not found."));
        }

        var lessons = await db.Lessons
            .AsNoTracking()
            .Where(l => l.CourseId == courseId)
            .OrderBy(l => l.OrderIndex)
            .ProjectTo<LessonDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return Ok(new ApiResponse<IReadOnlyList<LessonDto>>(lessons));
    }

    [HttpPost("api/lessons")]
    public async Task<ActionResult<ApiResponse<LessonDto>>> Create([FromBody] LessonCreateRequestDto request, CancellationToken cancellationToken)
    {
        var courseExists = await db.Courses.AsNoTracking().AnyAsync(c => c.CourseId == request.CourseId, cancellationToken);
        if (!courseExists)
        {
            return BadRequest(new ApiError("CourseId is invalid."));
        }

        var lesson = new Lesson
        {
            CourseId = request.CourseId,
            Title = request.Title.Trim(),
            Content = request.Content?.Trim(),
            OrderIndex = request.OrderIndex
        };

        db.Lessons.Add(lesson);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetByCourse), new { courseId = lesson.CourseId }, new ApiResponse<LessonDto>(mapper.Map<LessonDto>(lesson)));
    }

    [HttpPut("api/lessons/{id:int}")]
    public async Task<ActionResult<ApiResponse<LessonDto>>> Update([FromRoute] int id, [FromBody] LessonUpdateRequestDto request, CancellationToken cancellationToken)
    {
        var lesson = await db.Lessons.FirstOrDefaultAsync(l => l.LessonId == id, cancellationToken);
        if (lesson is null)
        {
            return NotFound(new ApiError("Lesson not found."));
        }

        lesson.Title = request.Title.Trim();
        lesson.Content = request.Content?.Trim();
        lesson.OrderIndex = request.OrderIndex;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new ApiResponse<LessonDto>(mapper.Map<LessonDto>(lesson)));
    }

    [HttpDelete("api/lessons/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var lesson = await db.Lessons.FirstOrDefaultAsync(l => l.LessonId == id, cancellationToken);
        if (lesson is null)
        {
            return NotFound(new ApiError("Lesson not found."));
        }

        db.Lessons.Remove(lesson);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
