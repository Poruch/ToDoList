using System.ComponentModel.DataAnnotations;

namespace Notes.Domain
{
    public enum TaskState
    {
        Not_start,
        Proccess,
        Completed
    }
    public class TaskItem
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; } = "";
        
        public string? Description { get; set; }
        
        public DateTime? Deadline { get; set; }
        public TaskState State { get; set; }
        public Guid CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
