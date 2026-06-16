using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Courses.Queries.GetCourseList
{
    public class CourseByCreatorListVm
    {
        public IList<CourseByCreatorLookupDto> Courses { get; set; }
    }
}
