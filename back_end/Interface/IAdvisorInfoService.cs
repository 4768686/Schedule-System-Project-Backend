using Model.Dto.AdvisorInfo;

namespace Interface
{
    /// <summary>
    /// 导师信息编辑服务接口
    /// </summary>
    public interface IAdvisorInfoService
    {
        /// <summary>
        /// 根据教师ID获取导师信息
        /// </summary>
        /// <param name="teacherId">教师ID</param>
        /// <returns>导师信息</returns>
        Task<AdvisorInfoRes?> GetAdvisorInfoByIdAsync(string teacherId);

        /// <summary>
        /// 更新导师信息
        /// </summary>
        /// <param name="teacherId">教师ID</param>
        /// <param name="req">更新请求参数</param>
        /// <returns>是否更新成功</returns>
        Task<bool> UpdateAdvisorInfoAsync(string teacherId, AdvisorInfoReq req);
    }
}
