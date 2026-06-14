using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.TaskItems.Queries.GetTaskItemList
{
    public class GetListTaskItemsQuery : IRequest<TaskItemListVm>
    {
        public Guid CourseId { get; set; }
    }
}
