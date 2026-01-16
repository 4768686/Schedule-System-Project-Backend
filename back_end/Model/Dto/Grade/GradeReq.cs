using System.ComponentModel.DataAnnotations;

namespace Model.Dto.Grade
{
    // 生成Excel请求
    public class GenerateGradeExcelReq
    {
        [Required(ErrorMessage = "课程ID不能为空")]
        public string CourseId { get; set; }

        [Required(ErrorMessage = "班级ID不能为空")]
        public string ClassId { get; set; }

        [Required(ErrorMessage = "学期不能为空")]
        [Range(0, 2, ErrorMessage = "学期必须是0、1或2")]
        public int Semester { get; set; }

        [Required(ErrorMessage = "年份不能为空")]
        [Range(2020, 2099, ErrorMessage = "年份格式不正确")]
        public int Year { get; set; }
    }

    // 上传成绩Excel请求
    public class UploadGradeExcelReq
    {
        [Required(ErrorMessage = "课程ID不能为空")]
        public string CourseId { get; set; }

        [Required(ErrorMessage = "班级ID不能为空")]
        public string ClassId { get; set; }

        [Required(ErrorMessage = "学期不能为空")]
        [Range(0, 2, ErrorMessage = "学期必须是0、1或2")]
        public int Semester { get; set; }

        [Required(ErrorMessage = "年份不能为空")]
        [Range(2020, 2099, ErrorMessage = "年份格式不正确")]
        public int Year { get; set; }
    }

    // 学生成绩数据
    public class StudentGradeData
    {
        public string StudentId { get; set; }
        public string Grade { get; set; }
    }
}
