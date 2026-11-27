using MediatR;
using Notes.Domain;

namespace Notes.Application.Reports.Queries.GetAdminOverdueReport
{
    public class GetAdminOverdueReportQuery : IRequest<AdminOverdueReportVm>
    {
        public Guid OwnerId { get; set; }
    }

    public class AdminOverdueReportVm
    {
        public DateTime ReportDate { get; set; } = DateTime.Now;
        public List<OverdueStudentItem> OverdueStudents { get; set; } = new();
    }

    public class OverdueStudentItem
    {
        public Guid StudentId { get; set; }
        public string CourseName { get; set; } = "";
        public string TaskTitle { get; set; } = "";
        public DateTime Deadline { get; set; }
        public int DaysOverdue { get; set; }
    }
}