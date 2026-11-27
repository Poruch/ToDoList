using MediatR;
using Notes.Domain;

namespace Notes.Application.Reports.Queries.GetStudentReport
{
    public class GetStudentReportQuery : IRequest<StudentReportVm>
    {
        public Guid CourseId { get; set; }
        public Guid StudentId { get; set; }
    }

    public class StudentReportVm
    {
        public string CourseName { get; set; } = "";
        public string StudentName { get; set; } = "";
        public DateTime ReportDate { get; set; } = DateTime.Now;
        public List<StudentTaskReportItem> Tasks { get; set; } = new();
    }

    public class StudentTaskReportItem
    {
        public string Title { get; set; } = "";
        public DateTime? Deadline { get; set; }
        public TaskState State { get; set; }
        public bool IsOverdue { get; set; }
    }
}