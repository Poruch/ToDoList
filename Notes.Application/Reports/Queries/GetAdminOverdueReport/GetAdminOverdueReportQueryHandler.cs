using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.Reports.Queries.GetAdminOverdueReport
{
    public class GetAdminOverdueReportQueryHandler : IRequestHandler<GetAdminOverdueReportQuery, AdminOverdueReportVm>
    {
        private readonly INotesDbContext _context;

        public GetAdminOverdueReportQueryHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task<AdminOverdueReportVm> Handle(GetAdminOverdueReportQuery request, CancellationToken cancellationToken)
        {
            var now = DateTime.Now;

            // Получаем все курсы админа
            var courses = await _context.Courses
                .Where(c => c.OwnerId == request.OwnerId)
                .Include(c => c.Tasks)
                .Include(c => c.StudentCourses)
                .ToListAsync(cancellationToken);

            var overdueItems = new List<OverdueStudentItem>();

            foreach (var course in courses)
            {
                foreach (var studentCourse in course.StudentCourses)
                {
                    foreach (var task in course.Tasks.Where(t => t.Deadline.HasValue && t.Deadline < now))
                    {
                        var studentTask = await _context.StudentTasks
                            .FirstOrDefaultAsync(st => st.StudentId == studentCourse.StudentId && st.TaskItemId == task.Id, cancellationToken);

                        // Если задание не завершено и дедлайн прошёл
                        if (studentTask == null || studentTask.State != TaskState.Completed)
                        {
                            overdueItems.Add(new OverdueStudentItem
                            {
                                StudentId = studentCourse.StudentId,
                                CourseName = course.Name,
                                TaskTitle = task.Title,
                                Deadline = task.Deadline!.Value,
                                DaysOverdue = (int)(now - task.Deadline.Value).TotalDays
                            });
                        }
                    }
                }
            }

            return new AdminOverdueReportVm
            {
                ReportDate = now,
                OverdueStudents = overdueItems.OrderByDescending(o => o.DaysOverdue).ToList()
            };
        }
    }
}