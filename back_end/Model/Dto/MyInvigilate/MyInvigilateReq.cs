using System.ComponentModel.DataAnnotations;

namespace Model.Dto.MyInvigilate
{
    // 生成座位表请求
    public class GenerateSeatingReq
    {
        [Required(ErrorMessage = "课程ID不能为空")]
        public string CourseId { get; set; }

        [Required(ErrorMessage = "班级ID不能为空")]
        public string ClassId { get; set; }

        [Required(ErrorMessage = "行数不能为空")]
        [Range(1, 20, ErrorMessage = "行数必须在1-20之间")]
        public int Rows { get; set; }

        [Required(ErrorMessage = "列数不能为空")]
        [Range(1, 20, ErrorMessage = "列数必须在1-20之间")]
        public int Columns { get; set; }

        [Required(ErrorMessage = "学生人数不能为空")]
        [Range(1, 100, ErrorMessage = "学生人数必须在1-100之间")]
        public int StudentCount { get; set; } = 50;
    }
}
