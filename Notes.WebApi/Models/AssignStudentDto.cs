namespace Notes.WebApi.Models
{
    public class AssignStudentDto
    {
        public Guid CourseId { get; set; }
        public Guid StudentId { get; set; }
    }
}