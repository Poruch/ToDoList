using FluentValidation;
using Notes.Application.TaskItems.Commands.CreateTaskItem;

namespace Notes.Application.TaskItems.Commands.CreateTaskItem
{
    internal class CreateTaskItemCommandValidation : AbstractValidator<CreateTaskItemCommand>
    {
        CreateTaskItemCommandValidation()
        {
            RuleFor(createTask => createTask.Title).NotEmpty().MaximumLength(250);
            RuleFor(createTask => createTask.CourseId).NotEqual(Guid.Empty);
        }
    }
}
