using FluentValidation;
using Notes.Application.Courses.Commands.CreateCourse;

namespace Notes.Application.Courses.Commands.CreateCourse
{
    internal class CreateCourseCommandValidation : AbstractValidator<CreateCourseCommand>
    {
        CreateCourseCommandValidation()
        {
            RuleFor(createCourse => createCourse.Name).NotEmpty().MaximumLength(250);
            RuleFor(createCourse => createCourse.ProfessorName).NotEmpty().MaximumLength(250);
            RuleFor(createCourse => createCourse.OwnerId).NotEqual(Guid.Empty);

        }
    }
}
