using MediatR;

namespace Notes.Application.StudentCourses.Commands.AssignCourseToStudent
{
    public class AssignCourseToStudentCommand : IRequest
    {
        public Guid CourseId { get; set; }
        public Guid StudentId { get; set; }
        public Guid OwnerId { get; set; }
    }
}