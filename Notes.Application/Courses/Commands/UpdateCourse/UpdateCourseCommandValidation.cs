using FluentValidation;
using Notes.Application.Courses.Commands.UpdateCourse;

namespace Notes.Application.Courses.Commands.UpdateCourse
{
    internal class UpdateCourseCommandValidation : AbstractValidator<UpdateCourseCommand>
    {
        UpdateCourseCommandValidation()
        {
            RuleFor(updateCourse => updateCourse.Id).NotEqual(Guid.Empty);
            RuleFor(updateCourse => updateCourse.Name).NotEmpty().MaximumLength(250);
            RuleFor(updateCourse => updateCourse.ProfessorName).NotEmpty().MaximumLength(250);
            RuleFor(updateCourse => updateCourse.OwnerId).NotEqual(Guid.Empty);
        }
    }
}
