using AutoMapper;
using Notes.Application.Common.Mapping;
using Notes.Application.Courses.Queries.GetCourseDetails;
using Notes.Domain;

namespace Notes.Application.Courses.Queries.GetDetailsQuery
{
    public class CourseDetailsVm
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string ProfessorName { get; set; } = "";
        public List<TaskItemVm> Tasks { get; set; } = new();
    }
}
