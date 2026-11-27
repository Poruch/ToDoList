using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.Courses.Commands.UpdateCourse
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand>
    {
        private readonly INotesDbContext _context;

        public UpdateCourseCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.OwnerId == request.OwnerId, cancellationToken);

            if (course == null)
                throw new UnauthorizedAccessException("Курс не найден или у вас нет прав");

            course.Name = request.Name;
            course.Description = request.Description;
            course.ProfessorName = request.ProfessorName;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}