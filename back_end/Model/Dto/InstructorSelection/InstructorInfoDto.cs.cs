using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.InstructorSelection
{
    public class InstructorInfoDto
    {
        public string SelectionId { get; set; } = null!;
        public string SelectionName { get; set; } = null!;
        public string TeacherId { get; set; } = null!;
        public string TeacherName { get; set; } = null!;
        public string? MajorName { get; set; }
        public string? Email { get; set; }
        public string? Telephone { get; set; }
        public int SelectedCount { get; set; }
        public int Capacity { get; set; }
        public string Status { get; set; } = "N";
    }
}