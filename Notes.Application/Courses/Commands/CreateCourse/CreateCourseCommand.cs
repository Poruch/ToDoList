using MediatR;

namespace Notes.Application.Courses.Commands.CreateCourse
{
    public class CreateCourseCommand : IRequest<Guid>
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string ProfessorName { get; set; } = "";
        public Guid OwnerId { get; set; }
    }
}