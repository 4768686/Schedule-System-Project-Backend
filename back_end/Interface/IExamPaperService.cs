using Model.Dto.Exam;
using Model.Other;

namespace Interface
{
    public interface IExamPaperService
    {
        /// <summary>
        /// 获取试卷列表
        /// </summary>
        /// <param name="searchParams">搜索参数</param>
        /// <returns>试卷列表</returns>
        Task<ApiResult> GetExamPaperListAsync(ExamPaperSearchParams searchParams);

        /// <summary>
        /// 获取试卷详情（包含文件内容）
        /// </summary>
        /// <param name="examId">考试ID</param>
        /// <returns>试卷详情</returns>
        Task<ApiResult> GetExamPaperDetailAsync(string examId);

        /// <summary>
        /// 下载试卷文件
        /// </summary>
        /// <param name="examId">考试ID</param>
        /// <returns>试卷文件内容</returns>
        Task<ApiResult> DownloadExamPaperAsync(string examId);
    }
}