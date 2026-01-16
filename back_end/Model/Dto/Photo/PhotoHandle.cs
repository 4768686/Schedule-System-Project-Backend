using System;

namespace Model.Dto.Photo
{
    // 头像审核搜索参数
    public class PhotoHandleSearchParams
    {
        public string? Id { get; set; }           // ID
        public string? Type { get; set; }         // 类型（学生、教师、其他）
    }

    // 头像审核列表项（不包含图片数据，用于列表显示）
    public class PhotoHandleItem
    {
        public string id { get; set; } = string.Empty;           // ID
        public string type { get; set; } = string.Empty;         // 类型
        public bool hasPhoto { get; set; }                       // 是否有图片
        public string typeDisplay { get; set; } = string.Empty;  // 类型显示文本
    }

    // 头像详情（包含图片的Base64编码）
    public class PhotoDetailItem
    {
        public string id { get; set; } = string.Empty;           // ID
        public string type { get; set; } = string.Empty;         // 类型
        public string? photoBase64 { get; set; }                 // 图片Base64编码
        public string typeDisplay { get; set; } = string.Empty;  // 类型显示文本
    }

    // 头像上传参数
    public class PhotoUploadParams
    {
        public string Id { get; set; } = string.Empty;           // ID
        public string Type { get; set; } = string.Empty;         // 类型
        public string PhotoBase64 { get; set; } = string.Empty;  // 图片Base64编码
    }

    // 批量删除参数
    public class PhotoBatchDeleteParams
    {
        public List<string> Ids { get; set; } = new List<string>();
    }

    // 单个删除参数
    public class PhotoSingleDeleteParams
    {
        public string Id { get; set; } = string.Empty;
    }

    // 批量同意参数
    public class PhotoBatchApproveParams
    {
        public List<string> Ids { get; set; } = new List<string>();
    }

    // 批量拒绝参数
    public class PhotoBatchRejectParams
    {
        public List<string> Ids { get; set; } = new List<string>();
    }
}