using MediatR;

namespace Notes.Application.Tasks.Commands.CreateTask
{
    public class CreateTaskCommand : IRequest<Guid>
    {
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
        public Guid CourseId { get; set; }
        public Guid OwnerId { get; set; }
    }
}