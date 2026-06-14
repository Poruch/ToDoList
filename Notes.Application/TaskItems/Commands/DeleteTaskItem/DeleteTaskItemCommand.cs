using MediatR;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.TaskItems.Commands.DeleteTaskItem
{
    public class DeleteTaskItemCommand : IRequest
    {
        public Guid Id { get; set; }
    }
}
