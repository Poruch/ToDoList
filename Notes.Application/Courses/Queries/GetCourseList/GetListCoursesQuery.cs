using MediatR;

namespace Notes.Application.Courses.Queries.GetCourseList
{
    public class GetCourseListQuery : IRequest<CourseListVm>
    {
        public Guid UserId { get; set; }
        public bool IsAdmin { get; set; }
    }


    public class CourseItemVm
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string ProfessorName { get; set; } = "";
        public int TasksCount { get; set; }
        public int StudentsCount { get; set; }
    }

}