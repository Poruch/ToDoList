using AutoMapper;
using Notes.Application.Common.Mapping;
using Notes.Application.Notes.Commands.CreateNode;
using Notes.Application.TaskItems.Commands.CreateTaskItem;
using Notes.Domain;

namespace Notes.WebApi.Models
{
    public class CreateTaskDto : IMapWith<CreateTaskItemCommand>
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
        public Guid CourseId { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<CreateTaskDto, CreateTaskItemCommand>();

        }
    }
}
