using FluentValidation;
using Notes.Application.TaskItems.Commands.UpdateTaskItem;

namespace Notes.Application.TaskItems.Commands.UpdateTaskItem
{
    internal class UpdateTaskItemCommandValidation : AbstractValidator<UpdateTaskItemCommand>
    {
        UpdateTaskItemCommandValidation()
        {
            RuleFor(updateTask => updateTask.Id).NotEqual(Guid.Empty);
            RuleFor(updateTask => updateTask.Title).NotEmpty().MaximumLength(250);
            RuleFor(updateTask => updateTask.CourseId).NotEqual(Guid.Empty);
        }
    }
}
