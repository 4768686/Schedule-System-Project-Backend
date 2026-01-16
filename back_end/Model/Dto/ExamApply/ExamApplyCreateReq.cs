using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Model.Dto.ExamApply
{
    // 用于接收前端创建申请时的表单数据
    public class ExamApplyCreateReq
    {
        [FromForm(Name = "courseId")]
        public string CourseId { get; set; } = null!;

        [FromForm(Name = "classId")]
        public string ClassId { get; set; } = null!;

        [FromForm(Name = "classroomId")]
        public string ClassroomId { get; set; } = null!;

        [FromForm(Name = "semester")]
        public int Semester { get; set; }

        [FromForm(Name = "year")]
        public int Year { get; set; }

        [FromForm(Name = "bookType")]
        public string BookType { get; set; } = null!;

        [FromForm(Name = "examType")]
        public string ExamType { get; set; } = null!;

        [FromForm(Name = "examTime")]
        public DateTime ExamTime { get; set; }// 选择的考试时间 (前端传来的是ISO 8601格式的字符串, 会被自动转换成DateTime)

        [FromForm(Name = "examDuration")]
        public int ExamDuration { get; set; } // 单位：分钟

        [FromForm(Name = "paperFile")]
        public IFormFile? PaperFile { get; set; }// 上传的试卷文件
    }
}
