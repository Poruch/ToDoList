using AutoMapper;
using Notes.Application.Common.Mapping;
using Notes.Domain;

namespace Notes.Application.Courses.Queries.GetCourseList
{
    public class CourseLookupDto : IMapWith<Course>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ProfessorName { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<Course, CourseLookupDto>()
                .ForMember(courseDto => courseDto.Name,
                    opt => opt.MapFrom(course => course.Name))
                .ForMember(courseDto => courseDto.ProfessorName,
                    opt => opt.MapFrom(course => course.ProfessorName))
                .ForMember(courseDto => courseDto.Id,
                    opt => opt.MapFrom(course => course.Id));
        }
    }
}
