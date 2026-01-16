using System;

namespace Model.Dto.Exam
{
    // 考试安排搜索参数
    public class ExamScheduleSearchParams
    {
        public string? ExamId { get; set; }         // 考试ID
        public string? CourseId { get; set; }       // 课程ID
        public string? TimeSlotId { get; set; }     // 时间段ID
        public string? ClassroomId { get; set; }    // 教室ID
        public int? Semester { get; set; }          // 学期（0/1）
        public int? Year { get; set; }              // 学年（YYYY）
    }

    // 考试安排列表项
    public class ExamScheduleItem
    {
        public string examId { get; set; } = string.Empty;         // 考试ID
        public string courseId { get; set; } = string.Empty;       // 课程ID
        public string courseName { get; set; } = string.Empty;     // 课程名称
        public string timeSlotId { get; set; } = string.Empty;     // 时间段ID
        public string timeSlotDisplay { get; set; } = string.Empty; // 时间段显示文本
        public string classroomId { get; set; } = string.Empty;    // 教室ID
        public int semester { get; set; }                          // 学期（0/1）
        public int year { get; set; }                              // 学年（YYYY）
        public string semesterDisplay { get; set; } = string.Empty; // 学期显示文本
    }
}