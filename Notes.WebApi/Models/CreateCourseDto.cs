using AutoMapper;
using Notes.Application.Common.Mapping;
using Notes.Application.Courses.Commands.CreateCourse;
using Notes.Application.Notes.Commands.CreateNode;
using Notes.Domain;

namespace Notes.WebApi.Models
{
    public class CreateCourseDto : IMapWith<CreateCourseCommand>
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string ProfessorName { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<CreateCourseDto, CreateCourseCommand>();

        }
    }
}
