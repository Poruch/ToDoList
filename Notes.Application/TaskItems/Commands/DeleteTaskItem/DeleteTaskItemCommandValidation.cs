using FluentValidation;
using Notes.Application.TaskItems.Commands.DeleteTaskItem;

namespace Notes.Application.TaskItems.Commands.DeleteTaskItem
{
    internal class DeleteTaskItemCommandValidation : AbstractValidator<DeleteTaskItemCommand>
    {
        DeleteTaskItemCommandValidation()
        {
            RuleFor(deleteTask => deleteTask.Id).NotEqual(Guid.Empty);
        }
    }
}
