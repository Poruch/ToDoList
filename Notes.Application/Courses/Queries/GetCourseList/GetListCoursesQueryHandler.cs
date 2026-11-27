using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;

namespace Notes.Application.Courses.Queries.GetCourseList
{
    public class GetCourseListQueryHandler : IRequestHandler<GetCourseListQuery, CourseListVm>
    {
        private readonly INotesDbContext _context;

        public GetCourseListQueryHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task<CourseListVm> Handle(GetCourseListQuery request, CancellationToken cancellationToken)
        {
            IQueryable<Domain.Course> query;

            if (request.IsAdmin)
            {
                // Админ видит все курсы
                query = _context.Courses;
            }
            else
            {
                // Студент видит только назначенные ему курсы
                query = _context.Courses
                    .Where(c => _context.StudentCourses
                        .Any(sc => sc.CourseId == c.Id && sc.StudentId == request.UserId));
            }

            var courses = await query
                .Include(c => c.Tasks)
                .Include(c => c.StudentCourses)
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);

            return new CourseListVm
            {
                Courses = courses.Select(c => new CourseItemVm
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ProfessorName = c.ProfessorName,
                    TasksCount = c.Tasks.Count,
                    StudentsCount = c.StudentCourses.Count
                }).ToList()
            };
        }
    }
}