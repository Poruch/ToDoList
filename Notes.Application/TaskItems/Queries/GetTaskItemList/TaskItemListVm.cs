using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.TaskItems.Queries.GetTaskItemList
{
    public class TaskItemListVm
    {
        public IList<TaskItemLookupDto> Tasks { get; set; }
    }
}
