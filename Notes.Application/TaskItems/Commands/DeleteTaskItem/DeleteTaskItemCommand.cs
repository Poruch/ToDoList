using MediatR;

namespace Notes.Application.Tasks.Commands.DeleteTask
{
    public class DeleteTaskCommand : IRequest
    {
        public Guid Id { get; set; }
        public Guid OwnerId { get; set; }
    }
}