using MediatR;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Courses.Commands.CreateCourse
{
    public class CreateCourseCommand : IRequest<Guid>
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string ProfessorName { get; set; }
    }
}
