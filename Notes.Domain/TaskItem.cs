using System.ComponentModel.DataAnnotations;

namespace Notes.Domain
{
    public class TaskItem
    {
        public Guid Id { get; set; }
        
        [Required]
        public string Title { get; set; } = "";
        
        public string? Description { get; set; }
        
        public DateTime? Deadline { get; set; }
        
        public Guid CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
