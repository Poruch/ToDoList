using MediatR;
using Notes.Domain;
using Notes.Application.Courses.Queries.GetDetailsQuery;
namespace Notes.Application.Courses.Queries.GetCourseDetails
{
    public class GetCourseDetailsQuery : IRequest<CourseDetailsVm>
    {
        public Guid CourseId { get; set; }
        public Guid UserId { get; set; }
        public bool IsAdmin { get; set; }
        public string? SortOrder { get; set; }      
        public string? StatusFilter { get; set; }   
    }



    public class TaskItemVm
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
        public TaskState State { get; set; }
        public bool IsOverdue => Deadline.HasValue && Deadline.Value < DateTime.Now && State != TaskState.Completed;
    }
}