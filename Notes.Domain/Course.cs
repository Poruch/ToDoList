using System.ComponentModel.DataAnnotations;

namespace Notes.Domain
{
    public class Course
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        
        public string? Description { get; set; }
        public Guid UserId { get; set; }
        public string ProfessorName { get; set; } = "";
        
        // Navigation properties
        public List<TaskItem> Tasks { get; set; } = new();
    }
}
