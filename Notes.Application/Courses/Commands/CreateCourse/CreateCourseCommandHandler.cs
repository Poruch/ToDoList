using MediatR;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.Courses.Commands.CreateCourse
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, Guid>
    {
        private readonly INotesDbContext _context;

        public CreateCourseCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = new Course
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                ProfessorName = request.ProfessorName,
                OwnerId = request.OwnerId
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync(cancellationToken);
            return course.Id;
        }
    }
}