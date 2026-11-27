using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.StudentCourses.Commands.AssignCourseToStudent
{
    public class AssignCourseToStudentCommandHandler : IRequestHandler<AssignCourseToStudentCommand>
    {
        private readonly INotesDbContext _context;

        public AssignCourseToStudentCommandHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task Handle(AssignCourseToStudentCommand request, CancellationToken cancellationToken)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.OwnerId == request.OwnerId, cancellationToken);

            if (course == null)
                throw new UnauthorizedAccessException("Курс не найден или у вас нет прав");

            var exists = await _context.StudentCourses
                .AnyAsync(sc => sc.CourseId == request.CourseId && sc.StudentId == request.StudentId, cancellationToken);

            if (exists)
                return; // Уже назначен

            _context.StudentCourses.Add(new StudentCourse
            {
                Id = Guid.NewGuid(),
                CourseId = request.CourseId,
                StudentId = request.StudentId,
                AssignedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}