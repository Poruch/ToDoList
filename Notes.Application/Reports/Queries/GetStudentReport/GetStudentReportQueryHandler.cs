using MediatR;
using Microsoft.EntityFrameworkCore;
using Notes.Application.Interafeces;
using Notes.Domain;

namespace Notes.Application.Reports.Queries.GetStudentReport
{
    public class GetStudentReportQueryHandler : IRequestHandler<GetStudentReportQuery, StudentReportVm>
    {
        private readonly INotesDbContext _context;

        public GetStudentReportQueryHandler(INotesDbContext context)
        {
            _context = context;
        }

        public async Task<StudentReportVm> Handle(GetStudentReportQuery request, CancellationToken cancellationToken)
        {
            var course = await _context.Courses
                .Include(c => c.Tasks)
                .FirstOrDefaultAsync(c => c.Id == request.CourseId, cancellationToken);

            if (course == null)
                throw new Exception("Курс не найден");

            var studentTasks = await _context.StudentTasks
                .Where(st => st.StudentId == request.StudentId && st.TaskItem.CourseId == request.CourseId)
                .ToListAsync(cancellationToken);

            return new StudentReportVm
            {
                CourseName = course.Name,
                StudentName = request.StudentId.ToString(), // В реальном приложении - имя из Identity
                ReportDate = DateTime.Now,
                Tasks = course.Tasks.Select(t =>
                {
                    var st = studentTasks.FirstOrDefault(x => x.TaskItemId == t.Id);
                    var state = st?.State ?? TaskState.Not_start;
                    return new StudentTaskReportItem
                    {
                        Title = t.Title,
                        Deadline = t.Deadline,
                        State = state,
                        IsOverdue = t.Deadline.HasValue && t.Deadline.Value < DateTime.Now && state != TaskState.Completed
                    };
                }).ToList()
            };
        }
    }
}