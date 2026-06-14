using AutoMapper;
using Notes.Application.Common.Mapping;
using Notes.Domain;

namespace Notes.Application.TaskItems.Queries.GetTaskItemList
{
    public class TaskItemLookupDto : IMapWith<TaskItem>
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public DateTime? Deadline { get; set; }
        public Guid CourseId { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<TaskItem, TaskItemLookupDto>()
                .ForMember(taskDto => taskDto.Title,
                    opt => opt.MapFrom(task => task.Title))
                .ForMember(taskDto => taskDto.Deadline,
                    opt => opt.MapFrom(task => task.Deadline))
                .ForMember(taskDto => taskDto.CourseId,
                    opt => opt.MapFrom(task => task.CourseId))
                .ForMember(taskDto => taskDto.Id,
                    opt => opt.MapFrom(task => task.Id));
        }
    }
}
