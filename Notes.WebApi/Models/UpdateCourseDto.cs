using AutoMapper;
using Notes.Application.Common.Mapping;
using Notes.Application.Courses.Commands.UpdateCourse;
using Notes.Application.Notes.Commands.CreateNode;

namespace Notes.WebApi.Models
{
    public class UpdateCourseDto : IMapWith<UpdateCourseCommand>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string ProfessorName { get; set; }
        public void Mapping(Profile profile)
        {
            profile.CreateMap<UpdateCourseDto, UpdateCourseCommand>();

        }
    }
}
