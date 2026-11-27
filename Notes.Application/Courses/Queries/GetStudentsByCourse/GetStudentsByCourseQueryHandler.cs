using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.StudentCourses.Queries.GetStudentsByCourse
{
    public class GetStudentsByCourseQueryHandler : IRequestHandler<GetStudentsByCourseQuery, List<AssignedStudentVm>>
    {
        private readonly INotesDbContext _context;

        public GetStudentsByCourseQueryHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task<List<AssignedStudentVm>> Handle(GetStudentsByCourseQuery request, CancellationToken cancellationToken)
        {
            // Проверяем, что курс принадлежит админу
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.OwnerId == request.OwnerId, cancellationToken);

            if (course == null)
                throw new UnauthorizedAccessException("Курс не найден или у вас нет прав");

            // Получаем всех студентов, назначенных на этот курс
            return await _context.StudentCourses
                .Where(sc => sc.CourseId == request.CourseId)
                .Select(sc => new AssignedStudentVm
                {
                    StudentId = sc.StudentId,
                    AssignedAt = sc.AssignedAt
                })
                .ToListAsync(cancellationToken);
        }
    }
}