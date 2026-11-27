using MediatR;
using Notes.Domain;

namespace Notes.Application.StudentTasks.Commands.UpdateStudentTaskState
{
    public class UpdateStudentTaskStateCommand : IRequest
    {
        public Guid TaskItemId { get; set; }
        public TaskState State { get; set; }
        public Guid StudentId { get; set; }
    }
}