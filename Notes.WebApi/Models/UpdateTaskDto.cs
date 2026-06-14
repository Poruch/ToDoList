using AutoMapper;
using Notes.Application.Common.Mapping;
using Notes.Application.Notes.Commands.CreateNode;
using Notes.Application.TaskItems.Commands.UpdateTaskItem;

namespace Notes.WebApi.Models
{
    public class UpdateTaskDto : IMapWith<UpdateTaskItemCommand>
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
        public Guid CourseId { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<UpdateTaskDto, UpdateTaskItemCommand>();

        }
    }
}
