using FluentValidation;
using Notes.Application.Courses.Queries.GetDetailsQuery;

namespace Notes.Application.Courses.Queries.GetDetailsQuery
{
    internal class GetCourseDetailsQueryValidation : AbstractValidator<GetCourseDetailsQuery>
    {
        GetCourseDetailsQueryValidation()
        {
            RuleFor(getCourse => getCourse.Id).NotEqual(Guid.Empty);
        }
    }
}
