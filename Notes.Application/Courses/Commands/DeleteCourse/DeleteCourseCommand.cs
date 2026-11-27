using MediatR;

namespace Notes.Application.Courses.Commands.DeleteCourse
{
    public class DeleteCourseCommand : IRequest
    {
        public Guid Id { get; set; }
        public Guid OwnerId { get; set; }
    }
}