using Interface;
using Model.Dto.Exam;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System.Linq;

namespace Service
{
    public class ExamPaperService : IExamPaperService
    {
        private readonly ISqlSugarClient _db;

        public ExamPaperService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取试卷列表
        /// </summary>
        public async Task<ApiResult> GetExamPaperListAsync(ExamPaperSearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== 开始查询试卷列表 ===");
                Console.WriteLine($"搜索参数: ExamId={searchParams.ExamId}, Comment={searchParams.Comment}");

                // 直接查询试卷信息表
                var query = _db.Queryable<ExamPaper>();

                // 构建查询条件  
                if (!string.IsNullOrEmpty(searchParams.ExamId))
                {
                    query = query.Where(p => p.ExamId.Contains(searchParams.ExamId));
                }

                if (!string.IsNullOrEmpty(searchParams.Comment))
                {
                    query = query.Where(p => p.Comment != null && p.Comment.Contains(searchParams.Comment));
                }

                // 应用Select转换为DTO
                var resultQuery = query.Select(p => new ExamPaperItem
                {
                    examId = p.ExamId,
                    comment = p.Comment ?? ""
                });

                var papers = await resultQuery.ToListAsync();
                
                // 在内存中进行排序
                papers = papers.OrderBy(p => p.examId).ToList();

                Console.WriteLine($"查询到 {papers.Count} 条记录");
                Console.WriteLine("=== 查询试卷列表完成 ===");
                
                return ResultHelper.Success(papers);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询试卷列表异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取试卷列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取试卷详情（包含文件内容）
        /// </summary>
        public async Task<ApiResult> GetExamPaperDetailAsync(string examId)
        {
            try
            {
                Console.WriteLine($"=== 开始获取试卷详情: {examId} ===");

                if (string.IsNullOrEmpty(examId))
                {
                    return ResultHelper.Error("考试ID不能为空");
                }

                // 直接查询试卷数据
                var examPaper = await _db.Queryable<ExamPaper>()
                .Where(p => p.ExamId == examId)
                .FirstAsync();

                if (examPaper == null)
                {
                    return ResultHelper.Error("未找到指定的试卷");
                }

                // 构建详情对象
                var detail = new ExamPaperDetail
                {
                    examId = examPaper.ExamId,
                    comment = examPaper.Comment ?? "",
                    hasPaper = examPaper.Paper != null,
                    paperContentBase64 = examPaper.Paper != null ? Convert.ToBase64String(examPaper.Paper) : null
                };

                Console.WriteLine("=== 获取试卷详情完成 ===");
                return ResultHelper.Success(detail);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取试卷详情异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取试卷详情失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 下载试卷文件
        /// </summary>
        public async Task<ApiResult> DownloadExamPaperAsync(string examId)
        {
            try
            {
                Console.WriteLine($"=== 开始下载试卷文件: {examId} ===");

                if (string.IsNullOrEmpty(examId))
                {
                    return ResultHelper.Error("考试ID不能为空");
                }

                var paper = await _db.Queryable<ExamPaper>()
                    .Where(p => p.ExamId == examId)
                    .Select(p => new { p.ExamId, p.Paper })
                    .FirstAsync();

                if (paper == null)
                {
                    return ResultHelper.Error("未找到指定的试卷");
                }

                if (paper.Paper == null || paper.Paper.Length == 0)
                {
                    return ResultHelper.Error("该试卷没有上传文件");
                }

                var result = new ExamPaperDownloadResult
                {
                    examId = paper.ExamId,
                    fileContent = Convert.ToBase64String(paper.Paper),
                    fileName = $"试卷_{paper.ExamId}.pdf"
                };

                Console.WriteLine("=== 下载试卷文件完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"下载试卷文件异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"下载试卷文件失败: {ex.Message}");
            }
        }
    }
}