using ELearningPlatform.Entities;
using Microsoft.EntityFrameworkCore;

namespace ELearningPlatform.Data;

public sealed class ElearningDbContext(DbContextOptions<ElearningDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Result> Results => Set<Result>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(b =>
        {
            b.HasKey(x => x.UserId);
            b.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            b.Property(x => x.Email).HasMaxLength(320).IsRequired();
            b.HasIndex(x => x.Email).IsUnique();
            b.Property(x => x.PasswordHash).HasMaxLength(1024).IsRequired();
            b.Property(x => x.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<Course>(b =>
        {
            b.HasKey(x => x.CourseId);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.Description).HasMaxLength(4000);
            b.Property(x => x.CreatedAt).IsRequired();

            b.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.Courses)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Lesson>(b =>
        {
            b.HasKey(x => x.LessonId);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.Content).HasMaxLength(8000);

            b.HasOne(x => x.Course)
                .WithMany(x => x.Lessons)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Quiz>(b =>
        {
            b.HasKey(x => x.QuizId);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();

            b.HasOne(x => x.Course)
                .WithMany(x => x.Quizzes)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Question>(b =>
        {
            b.HasKey(x => x.QuestionId);
            b.Property(x => x.QuestionText).HasMaxLength(2000).IsRequired();
            b.Property(x => x.OptionA).HasMaxLength(1000).IsRequired();
            b.Property(x => x.OptionB).HasMaxLength(1000).IsRequired();
            b.Property(x => x.OptionC).HasMaxLength(1000).IsRequired();
            b.Property(x => x.OptionD).HasMaxLength(1000).IsRequired();
            b.Property(x => x.CorrectAnswer).HasMaxLength(1).IsRequired();

            b.HasOne(x => x.Quiz)
                .WithMany(x => x.Questions)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Result>(b =>
        {
            b.HasKey(x => x.ResultId);
            b.Property(x => x.AttemptDate).IsRequired();

            b.HasOne(x => x.User)
                .WithMany(x => x.Results)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.Quiz)
                .WithMany(x => x.Results)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}
