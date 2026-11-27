using FluentValidation;
using Notes.Application.TaskItems.Commands.UpdateTaskItem;
using Notes.Application.Tasks.Commands.UpdateTask;

namespace Notes.Application.TaskItems.Commands.UpdateTaskItem
{
    internal class UpdateTaskItemCommandValidation : AbstractValidator<UpdateTaskCommand>
    {
        UpdateTaskItemCommandValidation()
        {
            RuleFor(updateTask => updateTask.Id).NotEqual(Guid.Empty);
            RuleFor(updateTask => updateTask.Title).NotEmpty().MaximumLength(250);
        }
    }
}
