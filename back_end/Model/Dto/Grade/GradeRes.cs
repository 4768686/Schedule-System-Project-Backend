using System;

namespace Model.Dto.Grade
{
    // 成绩登记课程响应
    public class GradeCourseRes
    {
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string ClassId { get; set; }
        public int Semester { get; set; }
        public int Year { get; set; }
        public int StudentCount { get; set; } // 选课学生数量
    }

    // 上传成绩结果响应
    public class UploadGradeRes
    {
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public string[]? FailureDetails { get; set; }
        public string? Summary { get; set; }
    }
}
