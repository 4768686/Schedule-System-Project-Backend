using System;

namespace Model.Dto.MyInvigilate
{
    // 监考课程响应
    public class InvigilateCourseRes
    {
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string ClassId { get; set; }
        public int Semester { get; set; }
        public int Year { get; set; }
        public int StudentCount { get; set; } = 50; // 固定50人
    }

    // 座位信息
    public class SeatInfoRes
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public string StudentName { get; set; }
    }

    // 座位表响应
    public class SeatingChartRes
    {
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string ClassId { get; set; }
        public int Rows { get; set; }
        public int Columns { get; set; }
        public int TotalSeats { get; set; }
        public int StudentCount { get; set; }
        public SeatInfoRes[][] Seats { get; set; }
    }
}
