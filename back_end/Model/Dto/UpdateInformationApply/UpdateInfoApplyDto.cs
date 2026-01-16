using System;

namespace Model.Dto.UpdateInformationApply
{
    // 更新信息申请搜索参数
    public class UpdateInfoApplySearchParams
    {
        public string? ApplicantId { get; set; }           // 申请人ID
        public string? ApplicantType { get; set; }         // 申请人类型
        public string? FinalDecision { get; set; }         // 审核状态（Y=同意/N=拒绝/P=处理中）
        public DateTime? ApplyTimeStart { get; set; }      // 申请时间开始
        public DateTime? ApplyTimeEnd { get; set; }        // 申请时间结束
    }

    // 更新信息申请列表项
    public class UpdateInfoApplyItem
    {
        public string ApplyId { get; set; } = string.Empty;           // 申请ID
        public string ApplicantId { get; set; } = string.Empty;       // 申请人ID
        public string ApplicantType { get; set; } = string.Empty;     // 申请人类型
        public DateTime ApplyTime { get; set; }                       // 申请时间
        public string Information { get; set; } = string.Empty;       // 修改原因
        public bool HasNewProfile { get; set; }                       // 是否有新简介
        public bool HasNewPhoto { get; set; }                         // 是否有新头像
        public DateTime? ReviewTime { get; set; }                     // 审核时间
        public string? ReviewComments { get; set; }                   // 审核意见
        public string FinalDecision { get; set; } = "P";              // 最终决定
        public string FinalDecisionDisplay { get; set; } = string.Empty;  // 决定显示文本
        public string ApplicantTypeDisplay { get; set; } = string.Empty;  // 申请人类型显示文本
    }

    // 更新信息申请详情
    public class UpdateInfoApplyDetail
    {
        public string ApplyId { get; set; } = string.Empty;           // 申请ID
        public string ApplicantId { get; set; } = string.Empty;       // 申请人ID
        public string ApplicantType { get; set; } = string.Empty;     // 申请人类型
        public DateTime ApplyTime { get; set; }                       // 申请时间
        public string Information { get; set; } = string.Empty;       // 修改原因
        public string? NewProfile { get; set; }                       // 新个人简介
        public string? NewPhotoBase64 { get; set; }                   // 新头像Base64编码
        public DateTime? ReviewTime { get; set; }                     // 审核时间
        public string? ReviewComments { get; set; }                   // 审核意见
        public string FinalDecision { get; set; } = "P";              // 最终决定
        public string FinalDecisionDisplay { get; set; } = string.Empty;  // 决定显示文本
        public string ApplicantTypeDisplay { get; set; } = string.Empty;  // 申请人类型显示文本
    }

    // 创建更新信息申请参数（用于头像申请）
    public class CreatePhotoApplyParams
    {
        public string ApplicantId { get; set; } = string.Empty;       // 申请人ID
        public string ApplicantType { get; set; } = string.Empty;     // 申请人类型
        public string Information { get; set; } = string.Empty;       // 申请原因
        public string NewPhotoBase64 { get; set; } = string.Empty;    // 新头像Base64编码
    }

    // 审核更新信息申请参数
    public class ReviewUpdateInfoApplyParams
    {
        public string ApplyId { get; set; } = string.Empty;           // 申请ID
        public string? ReviewComments { get; set; }                   // 审核意见（可为空）
        public string FinalDecision { get; set; } = string.Empty;     // 最终决定（Y=同意/N=拒绝）
    }

    // 批量审核参数
    public class BatchReviewUpdateInfoApplyParams
    {
        public List<string> ApplyIds { get; set; } = new List<string>();  // 申请ID列表
        public string? ReviewComments { get; set; }                        // 审核意见（可为空）
        public string FinalDecision { get; set; } = string.Empty;         // 最终决定（Y=同意/N=拒绝）
    }
}