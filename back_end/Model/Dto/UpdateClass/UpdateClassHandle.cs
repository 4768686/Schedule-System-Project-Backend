using System;

namespace Model.Dto.UpdateClass
{
    // 授课处理参数
    public class UpdateClassHandleParams
    {
        public string ApplyId { get; set; } = string.Empty;        // 申请ID
        public string Decision { get; set; } = string.Empty;       // 处理决定 (Y:同意, N:拒绝, P:处理中)
        public string ReviewComments { get; set; } = string.Empty; // 审核意见
        public int ReviewerId { get; set; }                        // 处理的管理员ID
    }

    // 授课处理搜索参数
    public class UpdateClassHandleSearchParams
    {
        public string? ApplyId { get; set; }        // 申请ID
        public string? TeacherId { get; set; }      // 教师ID
        public string? CourseId { get; set; }       // 课程ID
        public string? State { get; set; }          // 处理状态
        public DateTime? StartDate { get; set; }    // 开始日期
        public DateTime? EndDate { get; set; }      // 结束日期
    }

    // 授课处理列表项
    public class UpdateClassHandleItem
    {
        public string applyId { get; set; } = string.Empty;        // 申请ID
        public string teacherId { get; set; } = string.Empty;      // 教师ID
        public string courseId { get; set; } = string.Empty;       // 课程ID
        public DateTime applyTime { get; set; }                    // 申请时间
        public string information { get; set; } = string.Empty;    // 申请原因
        public DateTime? reviewTime { get; set; }                  // 审核时间
        public string reviewComments { get; set; } = string.Empty; // 审核意见
        public string state { get; set; } = string.Empty;          // 状态
        // 扩展信息 - 可以包含教师姓名、课程名称等关联信息
        public string teacherName { get; set; } = string.Empty;    // 教师姓名
        public string courseName { get; set; } = string.Empty;     // 课程名称
    }

    // 批量操作参数
    public class UpdateClassBatchParams
    {
        public List<string> Ids { get; set; } = new List<string>();
    }

    // 单个操作参数
    public class UpdateClassSingleParams
    {
        public string Id { get; set; } = string.Empty;
        public string ReviewComments { get; set; } = string.Empty;
        public int ReviewerId { get; set; }
    }
}