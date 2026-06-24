using AutoMapper;
using ELearningPlatform.Dtos;
using ELearningPlatform.Entities;

namespace ELearningPlatform.Mapping;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>();
        CreateMap<Course, CourseListDto>();
        CreateMap<Lesson, LessonDto>();
        CreateMap<Quiz, QuizDto>();
        CreateMap<Question, QuestionDto>();
    }
}
