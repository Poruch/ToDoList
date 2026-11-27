using FluentValidation;
using Notes.Application.TaskItems.Commands.DeleteTaskItem;
using Notes.Application.Tasks.Commands.DeleteTask;

namespace Notes.Application.TaskItems.Commands.DeleteTaskItem
{
    internal class DeleteTaskItemCommandValidation : AbstractValidator<DeleteTaskCommand>
    {
        DeleteTaskItemCommandValidation()
        {
            RuleFor(deleteTask => deleteTask.Id).NotEqual(Guid.Empty);
        }
    }
}
