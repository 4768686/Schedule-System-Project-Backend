using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.Invigilate
{
    // 监考信息数据传输对象
    public class InvigilateDto
    {
        public string CourseId { get; set; } = null!;
        public int Semester { get; set; }
        public int Year { get; set; }
        public string CourseName { get; set; } = null!;
        public DateTime ExamTime { get; set; }// 考试开始的时间
        public string ExamLocation { get; set; } = null!;// 考试的地点
        public int StudentCount { get; set; } // 参加学生人数
    }
}
