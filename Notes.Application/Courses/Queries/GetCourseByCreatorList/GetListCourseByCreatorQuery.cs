using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Courses.Queries.GetCourseList
{
    public class GetListCourseByCreatorQuery : IRequest<CourseByCreatorListVm>
    {
        public Guid UserId { get; set; }
    }
}
