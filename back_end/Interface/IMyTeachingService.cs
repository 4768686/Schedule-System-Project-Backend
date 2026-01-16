using Model.Dto.MyTeaching;
using Model.Other;

namespace Interface
{
    public interface IMyTeachingService
    {
        /// <summary>
        /// 获取我的授课信息
        /// </summary>
        Task<ApiResult> GetMyTeachingAsync(MyTeachingSearchParams searchParams);
        
        /// <summary>
        /// 获取我的授课课程班级列表
        /// </summary>
        Task<ApiResult> GetMyTeachingClassesAsync(MyTeachingSearchParams searchParams);
        
        /// <summary>
        /// 获取指定班级的学生信息
        /// </summary>
        Task<ApiResult> GetClassStudentsAsync(MyTeachingSearchParams searchParams);
    }
}
