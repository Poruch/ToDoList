using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.TaskItems.Queries.GetDetailsQuery
{
    public class GetTaskItemDetailsQuery : IRequest<TaskItemDetailsVm>
    {
        public Guid Id { get; set; }
    }
}
