using MediatR;

namespace Notes.Application.Courses.Commands.UpdateCourse
{
    public class UpdateCourseCommand : IRequest
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string ProfessorName { get; set; } = "";
        public Guid OwnerId { get; set; }
    }
}