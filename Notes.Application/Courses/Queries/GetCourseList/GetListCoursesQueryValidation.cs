using FluentValidation;
using Notes.Application.Courses.Queries.GetCourseList;

namespace Notes.Application.Courses.Queries.GetCourseList
{
    internal class GetListCourseQueryValidation : AbstractValidator<GetListCoursesQuery>
    {
        GetListCourseQueryValidation()
        {
        }
    }
}
