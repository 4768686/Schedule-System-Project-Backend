using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.SemesterCourse
{
    public class ScheduleItemDto
    {
        public string CourseId { get; set; }
        public string ClassId { get; set; }
        public string CourseName { get; set; }
        public string TeacherName { get; set; }
        public string Classroom { get; set; }
        public int WeekDay { get; set; } // 星期几 (1-7)
        public int Period { get; set; }  // 节次 (1-5)
    }
}
