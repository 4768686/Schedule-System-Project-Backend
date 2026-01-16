// SelectionRoundDto.cs
using System;

namespace Model.Dto.Selection
{
    public class SelectionRoundDto
    {
        public string SelectionId { get; set; } = null!;
        public string Information { get; set; } = null!;
        public DateTime BeginTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsActive { get; set; }
        public int Type { get; set; } // 0:随机踢人 1:人满为止
        public int Semester { get; set; } // 0:第一学期 1:第二学期
        public int Year { get; set; } // 学年
    }
}