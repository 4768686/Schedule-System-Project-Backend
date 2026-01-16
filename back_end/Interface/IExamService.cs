using Model.Dto.Exam;
using Model.Other;

namespace Interface
{
    public interface IExamService
    {
        /// <summary>
        /// 获取考试安排列表
        /// </summary>
        /// <param name="searchParams">搜索参数</param>
        /// <returns>考试安排列表</returns>
        Task<ApiResult> GetExamScheduleListAsync(ExamScheduleSearchParams searchParams);
    }
}