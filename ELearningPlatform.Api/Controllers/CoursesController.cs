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
[Route("api/courses")]
public sealed class CoursesController(ElearningDbContext db, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CourseListDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var courses = await db.Courses
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAt)
            .ProjectTo<CourseListDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return Ok(new ApiResponse<IReadOnlyList<CourseListDto>>(courses));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<CourseDetailsDto>>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var course = await db.Courses
            .AsNoTracking()
            .Include(c => c.Lessons)
            .Include(c => c.Quizzes)
            .FirstOrDefaultAsync(c => c.CourseId == id, cancellationToken);

        if (course is null)
        {
            return NotFound(new ApiError("Course not found."));
        }

        var lessons = course.Lessons
            .OrderBy(l => l.OrderIndex)
            .Select(l => mapper.Map<LessonDto>(l))
            .ToList();

        var quizzes = course.Quizzes
            .Select(q => mapper.Map<QuizDto>(q))
            .ToList();

        var dto = new CourseDetailsDto(
            course.CourseId,
            course.Title,
            course.Description,
            course.CreatedBy,
            course.CreatedAt,
            lessons,
            quizzes);

        return Ok(new ApiResponse<CourseDetailsDto>(dto));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CourseListDto>>> Create([FromBody] CourseCreateRequestDto request, CancellationToken cancellationToken)
    {
        var userExists = await db.Users.AsNoTracking().AnyAsync(u => u.UserId == request.CreatedByUserId, cancellationToken);
        if (!userExists)
        {
            return BadRequest(new ApiError("CreatedByUserId is invalid."));
        }

        var course = new Course
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            CreatedBy = request.CreatedByUserId,
            CreatedAt = DateTime.UtcNow
        };

        db.Courses.Add(course);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = course.CourseId }, new ApiResponse<CourseListDto>(mapper.Map<CourseListDto>(course)));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<CourseListDto>>> Update([FromRoute] int id, [FromBody] CourseUpdateRequestDto request, CancellationToken cancellationToken)
    {
        var course = await db.Courses.FirstOrDefaultAsync(c => c.CourseId == id, cancellationToken);
        if (course is null)
        {
            return NotFound(new ApiError("Course not found."));
        }

        course.Title = request.Title.Trim();
        course.Description = request.Description?.Trim();

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new ApiResponse<CourseListDto>(mapper.Map<CourseListDto>(course)));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var course = await db.Courses.FirstOrDefaultAsync(c => c.CourseId == id, cancellationToken);
        if (course is null)
        {
            return NotFound(new ApiError("Course not found."));
        }

        db.Courses.Remove(course);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
