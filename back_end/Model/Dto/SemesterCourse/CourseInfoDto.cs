using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.SemesterCourse
{
    public class CourseInfoDto
    {
        public string CourseId { get; set; }
        public string ClassId { get; set; }
        public string CourseName { get; set; }
        public string CourseType { get; set; }
        public int Credits { get; set; }
        public string AssessmentType { get; set; }
        public string TeacherName { get; set; }
    }
}
