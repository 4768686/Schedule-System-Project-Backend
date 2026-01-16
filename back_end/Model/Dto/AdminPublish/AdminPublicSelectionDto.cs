using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.AdminPublish
{
    public class AdminPublicSelectionDto
    {
        public string SelectionId { get; set; } = null!;
        public string Information { get; set; } = null!;
        public DateTime BeginTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsActive { get; set; }
        public int Type { get; set; } // 0:随机踢人 1:人满为止
        public int Semester { get; set; } // 0:第一学期 1:第二学期
        public int Year { get; set; } // 学年
        public string IsProcessed { get; set; } // 是否已处理
        public List<SelectionCourseDto> Courses { get; set; } = new List<SelectionCourseDto>();
        public List<SelectionMajorDto> Majors { get; set; } = new List<SelectionMajorDto>();
    }

    public class SelectionCourseDto
    {
        public string CourseId { get; set; } = null!;
        public string CourseName { get; set; } = null!;
        public int Credits { get; set; }
        public string IsSelect { get; set; } = "N";
    }

    public class SelectionMajorDto
    {
        public string MajorId { get; set; } = null!;
        public string MajorName { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
    }

    public class CreateSelectionDto
    {
        public string Information { get; set; } = null!;
        public DateTime BeginTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Type { get; set; } // 0:随机踢人 1:人满为止
        public int Semester { get; set; } // 0:第一学期 1:第二学期
        public int Year { get; set; } // 学年
        public List<string> CourseIds { get; set; } = new List<string>();
        public List<string> MajorIds { get; set; } = new List<string>();
    }

    public class UpdateSelectionDto
    {
        public string SelectionId { get; set; } = null!;
        public string? Information { get; set; }
        public DateTime? BeginTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? Type { get; set; } // 0:随机踢人 1:人满为止
        public int? Semester { get; set; } // 0:第一学期 1:第二学期
        public int? Year { get; set; } // 学年
        public List<string>? CourseIds { get; set; }
        public List<string>? MajorIds { get; set; }
    }

    // 处理选课结果DTO
    public class ProcessSelectionResultDto
    {
        public string SelectionId { get; set; } = null!;
        public bool ForceProcess { get; set; } = false; // 是否强制处理（即使选课未结束）
    }
}