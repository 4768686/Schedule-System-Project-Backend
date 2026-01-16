using System;

namespace Model.Dto.MyExam
{
    // 学生考试信息响应
    public class MyExamRes
    {
        public string ExamId { get; set; }
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string TimeSlotId { get; set; }
        public string ClassroomId { get; set; }
        public int Semester { get; set; }
        public int Year { get; set; }
        public string? ExamDate { get; set; } // 考试日期
        public string? ExamTime { get; set; } // 考试时间
    }
}
