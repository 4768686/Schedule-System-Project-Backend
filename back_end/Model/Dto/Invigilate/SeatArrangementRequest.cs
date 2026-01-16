using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.Invigilate
{
    // 座位安排请求数据传输对象
    public class SeatArrangementRequest
    {
        public string CourseId { get; set; } = null!;
        public int Semester { get; set; }
        public int Year { get; set; }
        public int TotalStudents { get; set; }
        public int Rows { get; set; }
        public int Cols { get; set; }
    }
}
