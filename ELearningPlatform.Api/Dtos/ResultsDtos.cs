namespace ELearningPlatform.Dtos;

public sealed record ResultDto(
    int ResultId,
    int UserId,
    int QuizId,
    string QuizTitle,
    int Score,
    DateTime AttemptDate);
