using System.ComponentModel.DataAnnotations;

namespace Notes.Domain
{
    public class Course
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = "";

        public string? Description { get; set; }

        [Required]
        public string ProfessorName { get; set; } = "";

        public Guid OwnerId { get; set; } // ID админа, создавшего курс

        // Навигационные свойства
        public List<TaskItem> Tasks { get; set; } = new();
        public List<StudentCourse> StudentCourses { get; set; } = new();
    }
}