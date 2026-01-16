using Interface;
using Model.Dto.ExamDelay;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System.Linq;

namespace Service
{
    public class ExamDelayService : IExamDelayService
    {
        private readonly ISqlSugarClient _db;

        public ExamDelayService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取缓考申请列表
        /// </summary>
        public async Task<ApiResult> GetExamDelayListAsync(ExamDelayHandleSearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== 开始查询缓考申请列表 ===");
                Console.WriteLine($"搜索参数: ApplyId={searchParams.ApplyId}, StudentId={searchParams.StudentId}, CourseId={searchParams.CourseId}, State={searchParams.State}");

                // 使用 SqlSugar 的 Queryable 方法
                var query = _db.Queryable<ExamDelayApply>();

                // 构建查询条件
                if (!string.IsNullOrEmpty(searchParams.ApplyId))
                {
                    query = query.Where(e => e.ApplyId == searchParams.ApplyId);
                }

                if (!string.IsNullOrEmpty(searchParams.StudentId))
                {
                    query = query.Where(e => e.StudentId.Contains(searchParams.StudentId));
                }

                if (!string.IsNullOrEmpty(searchParams.CourseId))
                {
                    query = query.Where(e => e.CourseId.Contains(searchParams.CourseId));
                }

                if (!string.IsNullOrEmpty(searchParams.State))
                {
                    query = query.Where(e => e.State == searchParams.State);
                }

                var examDelayApplies = await query.OrderByDescending(e => e.ApplyDate).ToListAsync();
                Console.WriteLine($"查询到 {examDelayApplies.Count} 条记录");

                // 转换为 DTO
                var result = examDelayApplies.Select(e => new ExamDelayHandleItem
                {
                    applyId = e.ApplyId ?? "",
                    studentId = e.StudentId ?? "",
                    courseId = e.CourseId ?? "",
                    applyDate = e.ApplyDate,
                    information = e.Information ?? "",
                    reviewTime = e.ReviewTime,
                    reviewComments = e.ReviewComments ?? "",
                    state = e.State ?? ""
                }).ToList();

                Console.WriteLine("=== 查询缓考申请列表完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询缓考申请列表异常: {ex.Message}");
                return ResultHelper.Error($"获取缓考申请列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量同意缓考申请
        /// </summary>
        public async Task<ApiResult> BatchApproveAsync(List<string> ids)
        {
            try
            {
                Console.WriteLine("=== 开始批量同意缓考申请 ===");
                Console.WriteLine($"待同意的申请ID数量: {ids?.Count ?? 0}");

                if (ids == null || ids.Count == 0)
                {
                    return ResultHelper.Error("请选择要同意的申请");
                }

                var result = await _db.Updateable<ExamDelayApply>()
                    .SetColumns(e => new ExamDelayApply
                    {
                        State = "Y",
                        ReviewTime = DateTime.Now
                    })
                    .Where(e => ids.Contains(e.ApplyId))
                    .ExecuteCommandAsync();

                Console.WriteLine($"批量同意操作影响的行数: {result}");
                return ResultHelper.Success($"成功同意 {result} 个缓考申请");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量同意操作异常: {ex.Message}");
                return ResultHelper.Error($"批量同意失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量拒绝缓考申请
        /// </summary>
        public async Task<ApiResult> BatchRejectAsync(List<string> ids)
        {
            try
            {
                Console.WriteLine("=== 开始批量拒绝缓考申请 ===");
                Console.WriteLine($"待拒绝的申请ID数量: {ids?.Count ?? 0}");

                if (ids == null || ids.Count == 0)
                {
                    return ResultHelper.Error("请选择要拒绝的申请");
                }

                var result = await _db.Updateable<ExamDelayApply>()
                    .SetColumns(e => new ExamDelayApply
                    {
                        State = "N",
                        ReviewTime = DateTime.Now
                    })
                    .Where(e => ids.Contains(e.ApplyId))
                    .ExecuteCommandAsync();

                Console.WriteLine($"批量拒绝操作影响的行数: {result}");
                return ResultHelper.Success($"成功拒绝 {result} 个缓考申请");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量拒绝操作异常: {ex.Message}");
                return ResultHelper.Error($"批量拒绝失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 同意单个缓考申请
        /// </summary>
        public async Task<ApiResult> ApproveAsync(string id, string reviewComments, int reviewerId)
        {
            try
            {
                Console.WriteLine("=== 开始单个同意缓考申请 ===");
                Console.WriteLine($"申请ID: {id}, 审核意见: {reviewComments}");

                if (string.IsNullOrEmpty(id))
                {
                    return ResultHelper.Error("申请ID不能为空");
                }

                var result = await _db.Updateable<ExamDelayApply>()
                    .SetColumns(e => new ExamDelayApply
                    {
                        State = "Y",
                        ReviewTime = DateTime.Now,
                        ReviewComments = reviewComments
                    })
                    .Where(e => e.ApplyId == id)
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    Console.WriteLine("=== 单个同意操作成功 ===");
                    return ResultHelper.Success("同意成功");
                }
                else
                {
                    return ResultHelper.Error("申请不存在或已被处理");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"单个同意操作异常: {ex.Message}");
                return ResultHelper.Error($"同意失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 拒绝单个缓考申请
        /// </summary>
        public async Task<ApiResult> RejectAsync(string id, string reviewComments, int reviewerId)
        {
            try
            {
                Console.WriteLine("=== 开始单个拒绝缓考申请 ===");
                Console.WriteLine($"申请ID: {id}, 审核意见: {reviewComments}");

                if (string.IsNullOrEmpty(id))
                {
                    return ResultHelper.Error("申请ID不能为空");
                }

                var result = await _db.Updateable<ExamDelayApply>()
                    .SetColumns(e => new ExamDelayApply
                    {
                        State = "N",
                        ReviewTime = DateTime.Now,
                        ReviewComments = reviewComments
                    })
                    .Where(e => e.ApplyId == id)
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    Console.WriteLine("=== 单个拒绝操作成功 ===");
                    return ResultHelper.Success("拒绝成功");
                }
                else
                {
                    return ResultHelper.Error("申请不存在或已被处理");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"单个拒绝操作异常: {ex.Message}");
                return ResultHelper.Error($"拒绝失败: {ex.Message}");
            }
        }
    }
}