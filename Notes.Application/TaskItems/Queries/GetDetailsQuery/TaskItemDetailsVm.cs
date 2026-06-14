using AutoMapper;
using Notes.Application.Common.Mapping;
using Notes.Domain;

namespace Notes.Application.TaskItems.Queries.GetDetailsQuery
{
    public class TaskItemDetailsVm : IMapWith<TaskItem>
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
        public Guid CourseId { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<TaskItem, TaskItemDetailsVm>()
                .ForMember(taskVm => taskVm.Title,
                    opt => opt.MapFrom(task => task.Title))
                .ForMember(taskVm => taskVm.Description,
                    opt => opt.MapFrom(task => task.Description))
                .ForMember(taskVm => taskVm.Deadline,
                    opt => opt.MapFrom(task => task.Deadline))
                .ForMember(taskVm => taskVm.CourseId,
                    opt => opt.MapFrom(task => task.CourseId))
                .ForMember(taskVm => taskVm.Id,
                    opt => opt.MapFrom(task => task.Id));
        }
    }
}
