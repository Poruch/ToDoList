using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Courses.Queries.GetDetailsQuery
{
    public class GetCourseDetailsQuery : IRequest<CourseDetailsVm>
    {
        public Guid Id { get; set; }
    }
}
