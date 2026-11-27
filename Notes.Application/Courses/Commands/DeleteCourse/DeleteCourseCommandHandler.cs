using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.Courses.Commands.DeleteCourse
{
    public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand>
    {
        private readonly INotesDbContext _context;

        public DeleteCourseCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.OwnerId == request.OwnerId, cancellationToken);

            if (course == null)
                throw new UnauthorizedAccessException("Курс не найден или у вас нет прав");

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}