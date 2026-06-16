using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.Courses.Commands.CreateCourse
{
    public class CreateCourseCommandHandler
        : IRequestHandler<CreateCourseCommand, Guid>
    {
        private readonly INotesDbContext _dbContext;
        public CreateCourseCommandHandler(INotesDbContext dbContext) =>
            _dbContext = dbContext;
        public async Task<Guid> Handle(CreateCourseCommand request,
            CancellationToken cancellationToken)
        {
            var course = new Course()
            {
                UserId = request.UserId,
                Id =Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                ProfessorName = request.ProfessorName,
            };

            await _dbContext.Courses.AddAsync(course, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return course.Id;
        }
    }
}
