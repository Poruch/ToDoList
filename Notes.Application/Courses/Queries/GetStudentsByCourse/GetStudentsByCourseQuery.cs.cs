using MediatR;

namespace Notes.Application.StudentCourses.Queries.GetStudentsByCourse
{
    public class GetStudentsByCourseQuery : IRequest<List<AssignedStudentVm>>
    {
        public Guid CourseId { get; set; }
        public Guid OwnerId { get; set; }
    }

    public class AssignedStudentVm
    {
        public Guid StudentId { get; set; }
        public DateTime AssignedAt { get; set; }
    }
}