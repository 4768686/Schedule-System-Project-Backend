using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dto.ExamApply
{
    // 用于向前端返回考试申请的详细信息
    public class ExamApplyRes
    {
        public string ApplyId { get; set; } = null!;
        public string CourseName { get; set; } = null!;
        public string ClassName { get; set; } = null!;
        public string? Location { get; set; }
        public string Status { get; set; } = null!;// 申请的当前状态 (P: 处理中, Y: 已同意, N: 已驳回)
        public DateTime ApplyDate { get; set; }// 申请提交的日期
        public DateTime ProposedTime { get; set; }// 申请的考试时间
        public string? PaperFileName { get; set; } // 试卷的原始文件名
        public string? ReviewComments { get; set; }// 管理员的审核意见或备注
    }
}
