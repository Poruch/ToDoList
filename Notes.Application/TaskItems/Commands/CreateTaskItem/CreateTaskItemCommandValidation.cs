using FluentValidation;
using Notes.Application.TaskItems.Commands.CreateTaskItem;
using Notes.Application.Tasks.Commands.CreateTask;

namespace Notes.Application.TaskItems.Commands.CreateTaskItem
{
    internal class CreateTaskItemCommandValidation : AbstractValidator<CreateTaskCommand>
    {
        CreateTaskItemCommandValidation()
        {
            RuleFor(createTask => createTask.Title).NotEmpty().MaximumLength(250);
            RuleFor(createTask => createTask.CourseId).NotEqual(Guid.Empty);
        }
    }
}
