using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Courses.Queries.GetDetailsQuery;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.Courses.Queries.GetCourseDetails
{
    public class GetCourseDetailsQueryHandler : IRequestHandler<GetCourseDetailsQuery, CourseDetailsVm>
    {
        private readonly INotesDbContext _context;

        public GetCourseDetailsQueryHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task<CourseDetailsVm> Handle(GetCourseDetailsQuery request, CancellationToken cancellationToken)
        {
            var course = await _context.Courses
                .Include(c => c.Tasks)
                    .ThenInclude(t => t.StudentTasks)
                .FirstOrDefaultAsync(c => c.Id == request.CourseId, cancellationToken);

            if (course == null)
                throw new Exception("Курс не найден");

            // Проверка доступа для студента
            if (!request.IsAdmin)
            {
                var hasAccess = await _context.StudentCourses
                    .AnyAsync(sc => sc.CourseId == request.CourseId && sc.StudentId == request.UserId, cancellationToken);

                if (!hasAccess)
                    throw new UnauthorizedAccessException("У вас нет доступа к этому курсу");
            }

            // Формируем список задач с учётом статуса конкретного студента
            var tasks = course.Tasks.Select(t =>
            {
                // Для админа берём состояние по умолчанию, для студента - его личное
                TaskState studentState;
                if (request.IsAdmin)
                {
                    studentState = TaskState.Not_start;
                }
                else
                {
                    var studentTask = t.StudentTasks.FirstOrDefault(st => st.StudentId == request.UserId);
                    studentState = studentTask?.State ?? TaskState.Not_start;
                }

                return new TaskItemVm
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Deadline = t.Deadline,
                    State = studentState
                };
            }).AsEnumerable();

            // ✅ Фильтрация по статусу
            if (!string.IsNullOrEmpty(request.StatusFilter) && Enum.TryParse<TaskState>(request.StatusFilter, out var filterState))
            {
                tasks = tasks.Where(t => t.State == filterState);
            }

            // ✅ Сортировка по дедлайну
            tasks = request.SortOrder switch
            {
                "asc" => tasks.OrderBy(t => t.Deadline ?? DateTime.MaxValue),
                "desc" => tasks.OrderByDescending(t => t.Deadline ?? DateTime.MaxValue),
                _ => tasks.OrderBy(t => t.Title)
            };

            return new CourseDetailsVm
            {
                Id = course.Id,
                Name = course.Name,
                Description = course.Description,
                ProfessorName = course.ProfessorName,
                Tasks = tasks.ToList()
            };
        }
    }
}