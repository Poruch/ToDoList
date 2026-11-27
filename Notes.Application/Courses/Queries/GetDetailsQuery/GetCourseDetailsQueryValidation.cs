using FluentValidation;
using Notes.Application.Courses.Queries.GetCourseDetails;
using Notes.Application.Courses.Queries.GetDetailsQuery;

namespace Notes.Application.Courses.Queries.GetDetailsQuery
{
    internal class GetCourseDetailsQueryValidation : AbstractValidator<GetCourseDetailsQuery>
    {
        GetCourseDetailsQueryValidation()
        {
            RuleFor(getCourse => getCourse.CourseId).NotEqual(Guid.Empty);
        }
    }
}
