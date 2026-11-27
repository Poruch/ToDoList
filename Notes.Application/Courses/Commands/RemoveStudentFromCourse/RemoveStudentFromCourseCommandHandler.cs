using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.StudentCourses.Commands.RemoveStudentFromCourse
{
    public class RemoveStudentFromCourseCommandHandler : IRequestHandler<RemoveStudentFromCourseCommand>
    {
        private readonly INotesDbContext _context;

        public RemoveStudentFromCourseCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task Handle(RemoveStudentFromCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.OwnerId == request.OwnerId, cancellationToken);

            if (course == null)
                throw new UnauthorizedAccessException("Курс не найден или у вас нет прав");

            var studentCourse = await _context.StudentCourses
                .FirstOrDefaultAsync(sc => sc.CourseId == request.CourseId && sc.StudentId == request.StudentId, cancellationToken);

            if (studentCourse != null)
            {
                _context.StudentCourses.Remove(studentCourse);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}