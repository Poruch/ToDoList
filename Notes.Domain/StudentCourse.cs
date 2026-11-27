namespace Notes.Domain
{
    public class StudentCourse
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }     
        public Guid CourseId { get; set; }
        public Course? Course { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}