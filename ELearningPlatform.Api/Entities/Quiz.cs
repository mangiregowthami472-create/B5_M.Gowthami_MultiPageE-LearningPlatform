namespace ELearningPlatform.Entities;

public sealed class Quiz
{
    public int QuizId { get; set; }
    public int CourseId { get; set; }
    public required string Title { get; set; }

    public Course? Course { get; set; }
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Result> Results { get; set; } = new List<Result>();
}
