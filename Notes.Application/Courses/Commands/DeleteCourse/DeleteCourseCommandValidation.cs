using FluentValidation;
using Notes.Application.Courses.Commands.DeleteCourse;

namespace Notes.Application.Courses.Commands.DeleteCourse
{
    internal class DeleteCourseCommandValidation : AbstractValidator<DeleteCourseCommand>
    {
        DeleteCourseCommandValidation()
        {
            RuleFor(deleteCourse => deleteCourse.Id).NotEqual(Guid.Empty);
            RuleFor(deleteCourse => deleteCourse.OwnerId).NotEqual(Guid.Empty);
        }
    }
}
