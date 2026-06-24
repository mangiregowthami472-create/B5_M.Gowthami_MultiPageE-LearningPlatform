using System.ComponentModel.DataAnnotations;

namespace ELearningPlatform.Dtos;

public sealed record QuizDto(int QuizId, int CourseId, string Title);

public sealed record QuestionDto(
    int QuestionId,
    int QuizId,
    string QuestionText,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD);

public sealed class QuizCreateRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;
}

public sealed class QuestionCreateRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int QuizId { get; set; }

    [Required]
    [StringLength(2000, MinimumLength = 2)]
    public string QuestionText { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string OptionA { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string OptionB { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string OptionC { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string OptionD { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^[ABCD]$")]
    public string CorrectAnswer { get; set; } = string.Empty;
}

public sealed record QuizAnswerDto(int QuestionId, string SelectedAnswer);

public sealed class QuizSubmitRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required]
    [MinLength(1)]
    public List<QuizAnswerDto> Answers { get; set; } = [];
}

public sealed record QuizSubmitResponseDto(int ResultId, int UserId, int QuizId, int Score, DateTime AttemptDate);
