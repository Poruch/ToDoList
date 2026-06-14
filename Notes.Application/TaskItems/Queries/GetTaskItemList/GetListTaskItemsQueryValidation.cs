using FluentValidation;
using Notes.Application.TaskItems.Queries.GetTaskItemList;

namespace Notes.Application.TaskItems.Queries.GetTaskItemList
{
    internal class GetListTaskItemsQueryValidation : AbstractValidator<GetListTaskItemsQuery>
    {
        GetListTaskItemsQueryValidation()
        {
            RuleFor(getTasks => getTasks.CourseId).NotEqual(Guid.Empty);
        }
    }
}
