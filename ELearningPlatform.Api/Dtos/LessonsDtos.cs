using System.ComponentModel.DataAnnotations;

namespace ELearningPlatform.Dtos;

public sealed record LessonDto(int LessonId, int CourseId, string Title, string? Content, int OrderIndex);

public sealed class LessonCreateRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(8000)]
    public string? Content { get; set; }

    [Range(0, int.MaxValue)]
    public int OrderIndex { get; set; }
}

public sealed class LessonUpdateRequestDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(8000)]
    public string? Content { get; set; }

    [Range(0, int.MaxValue)]
    public int OrderIndex { get; set; }
}
