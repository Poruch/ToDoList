using AutoMapper;
using Notes.Application.Common.Mapping;
using Notes.Domain;

namespace Notes.Application.Courses.Queries.GetDetailsQuery
{
    public class CourseDetailsVm : IMapWith<Course>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string ProfessorName { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<Course, CourseDetailsVm>()
                .ForMember(courseVm => courseVm.Name,
                    opt => opt.MapFrom(course => course.Name))
                .ForMember(courseVm => courseVm.Description,
                    opt => opt.MapFrom(course => course.Description))
                .ForMember(courseVm => courseVm.ProfessorName,
                    opt => opt.MapFrom(course => course.ProfessorName))
                .ForMember(courseVm => courseVm.Id,
                    opt => opt.MapFrom(course => course.Id));
        }
    }
}
