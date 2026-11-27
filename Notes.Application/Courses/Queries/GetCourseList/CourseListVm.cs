using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Courses.Queries.GetCourseList
{
    public class CourseListVm
    {
        public List<CourseItemVm> Courses { get; set; } = new();
    }
}
