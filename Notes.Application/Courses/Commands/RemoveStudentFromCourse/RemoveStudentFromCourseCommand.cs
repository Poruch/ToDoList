using MediatR;

namespace Notes.Application.StudentCourses.Commands.RemoveStudentFromCourse
{
    public class RemoveStudentFromCourseCommand : IRequest
    {
        public Guid CourseId { get; set; }
        public Guid StudentId { get; set; }
        public Guid OwnerId { get; set; }
    }
}