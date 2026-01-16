using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.CompetitionApply
{
    public class CompetitionApplyReq
    {
        public string StudentId { get; set; } = string.Empty;        // 学生ID
        public string ContestId { get; set; } = string.Empty;        // 竞赛ID
    }

    // 教师为学生报名请求
    public class TeacherApplyForStudentReq
    {
        public string TeacherId { get; set; } = string.Empty;        // 教师ID
        public string StudentId { get; set; } = string.Empty;        // 学生ID
        public string ContestId { get; set; } = string.Empty;        // 竞赛ID
    }

    // 教师的学生信息
    public class TeacherStudentItem
    {
        public string StudentId { get; set; } = string.Empty;        // 学生ID
        public string StudentName { get; set; } = string.Empty;      // 学生姓名
        public string MajorId { get; set; } = string.Empty;          // 专业ID
        public string Email { get; set; } = string.Empty;            // 邮箱
        public string Telephone { get; set; } = string.Empty;        // 电话
    }

    // 可报名的竞赛信息
    public class AvailableCompetitionItem
    {
        public string ContestId { get; set; } = string.Empty;        // 竞赛ID
        public string ContestName { get; set; } = string.Empty;      // 竞赛名称
        public DateTime ContestTime { get; set; }                    // 竞赛时间
        public string ContestGrade { get; set; } = string.Empty;     // 竞赛等级
        public int MaxParticipants { get; set; }                     // 最大参与人数
        public string Information { get; set; } = string.Empty;      // 竞赛描述
    }
}