using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.ExamApply
{
    // 用于向前端返回老师所教的课程和班级列表
    public class TeacherCourseRes
    {
        public string CourseId { get; set; } = null!;
        public string CourseName { get; set; } = null!;
        public List<ClassInfo> Classes { get; set; } = new List<ClassInfo>();// 该课程下，老师负责的所有教学班的列表
    }

    // 表示班级信息的类
    public class ClassInfo
    {
        public string ClassId { get; set; } = null!;
        public string ClassName { get; set; } = null!;
    }
}
