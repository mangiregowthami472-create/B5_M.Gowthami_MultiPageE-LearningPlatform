using System.ComponentModel.DataAnnotations;

namespace ELearningPlatform.Dtos;

public sealed record CourseListDto(int CourseId, string Title, string? Description, int CreatedBy, DateTime CreatedAt);

public sealed record CourseDetailsDto(
    int CourseId,
    string Title,
    string? Description,
    int CreatedBy,
    DateTime CreatedAt,
    IReadOnlyList<LessonDto> Lessons,
    IReadOnlyList<QuizDto> Quizzes);

public sealed class CourseCreateRequestDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int CreatedByUserId { get; set; }
}

public sealed class CourseUpdateRequestDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; set; }
}
