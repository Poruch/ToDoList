using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.TaskItems.Commands.CreateTaskItem
{
    public class CreateTaskItemCommand : IRequest<Guid>
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
        public Guid CourseId { get; set; }
    }
}
