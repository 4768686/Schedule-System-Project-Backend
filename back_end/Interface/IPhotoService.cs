using Model.Dto.Photo;
using Model.Other;

namespace Interface
{
    public interface IPhotoService
    {
        /// <summary>
        /// 获取头像列表
        /// </summary>
        /// <param name="searchParams">搜索参数</param>
        /// <returns>头像列表</returns>
        Task<ApiResult> GetPhotoListAsync(PhotoHandleSearchParams searchParams);

        /// <summary>
        /// 获取头像详情（包含图片数据）
        /// </summary>
        /// <param name="id">头像ID</param>
        /// <returns>头像详情</returns>
        Task<ApiResult> GetPhotoDetailAsync(string id);

        /// <summary>
        /// 上传/更新头像
        /// </summary>
        /// <param name="uploadParams">上传参数</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> UploadPhotoAsync(PhotoUploadParams uploadParams);

        /// <summary>
        /// 批量删除头像
        /// </summary>
        /// <param name="ids">头像ID列表</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> BatchDeleteAsync(List<string> ids);

        /// <summary>
        /// 删除单个头像
        /// </summary>
        /// <param name="id">头像ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> DeleteAsync(string id);

        /// <summary>
        /// 从更新申请的头像数据更新到PHOTOS表（审核通过时调用）
        /// </summary>
        /// <param name="applicantId">申请人ID</param>
        /// <param name="applicantType">申请人类型</param>
        /// <param name="newPhotoBase64">新头像Base64数据</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> UpdatePhotoFromApplyAsync(string applicantId, string applicantType, string? newPhotoBase64);

        /// <summary>
        /// 清空PHOTOS表中的头像数据（审核不通过时调用）
        /// </summary>
        /// <param name="applicantId">申请人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResult> ClearPhotoAsync(string applicantId);
    }
}