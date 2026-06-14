using FluentValidation;
using Notes.Application.TaskItems.Queries.GetDetailsQuery;

namespace Notes.Application.TaskItems.Queries.GetDetailsQuery
{
    internal class GetTaskItemDetailsQueryValidation : AbstractValidator<GetTaskItemDetailsQuery>
    {
        GetTaskItemDetailsQueryValidation()
        {
            RuleFor(getTask => getTask.Id).NotEqual(Guid.Empty);
        }
    }
}
