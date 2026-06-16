using FluentValidation;
using Notes.Application.Courses.Queries.GetCourseList;

namespace Notes.Application.Courses.Queries.GetCourseList
{
    internal class GetListCourseByCreatorQueryValidation : AbstractValidator<GetListCourseByCreatorQuery>
    {
        GetListCourseByCreatorQueryValidation()
        {
            RuleFor(getCourse => getCourse.UserId).NotEqual(Guid.Empty);
        }
    }
}
