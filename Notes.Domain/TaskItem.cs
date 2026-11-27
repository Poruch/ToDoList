using System.ComponentModel.DataAnnotations;

namespace Notes.Domain
{
    public enum TaskState
    {
        Not_start = 0,
        Proccess = 1,
        Completed = 2
    }

    public class TaskItem
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = "";

        public string? Description { get; set; }

        public DateTime? Deadline { get; set; }

        public Guid CourseId { get; set; }
        public Course? Course { get; set; }

        // Навигационное свойство
        public List<StudentTask> StudentTasks { get; set; } = new();
    }
}