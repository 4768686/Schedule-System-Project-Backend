using Interface;
using Model.Dto.Instructor;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System.Linq;

namespace Service
{
    public class InstructorService : IInstructorService
    {
        private readonly ISqlSugarClient _db;

        public InstructorService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取导师申请列表
        /// </summary>
        public async Task<ApiResult> GetInstructorApplyListAsync(InstructorHandleSearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== 开始查询导师申请列表 ===");
                Console.WriteLine($"搜索参数: ApplyId={searchParams.ApplyId}, TeacherId={searchParams.TeacherId}, FinalDecision={searchParams.FinalDecision}");

                // 使用 SqlSugar 的 Queryable 方法
                var query = _db.Queryable<InstructorApply>();

                // 构建查询条件
                if (!string.IsNullOrEmpty(searchParams.ApplyId))
                {
                    query = query.Where(i => i.ApplyId == searchParams.ApplyId);
                }

                if (!string.IsNullOrEmpty(searchParams.TeacherId))
                {
                    query = query.Where(i => i.TeacherId.Contains(searchParams.TeacherId));
                }

                if (!string.IsNullOrEmpty(searchParams.FinalDecision))
                {
                    query = query.Where(i => i.FinalDecision == searchParams.FinalDecision);
                }

                // 左连接教师表以获取教师姓名
                var list = await query
                    .LeftJoin<Teacher>((i, t) => i.TeacherId == t.TeacherId)
                    .OrderBy((i, t) => i.ApplyTime, OrderByType.Desc)
                    .Select((i, t) => new
                    {
                        ApplyId = i.ApplyId,
                        TeacherId = i.TeacherId,
                        TeacherName = t.TeacherName,
                        Information = i.Information,
                        ApplyTime = i.ApplyTime,
                        ReviewTime = i.ReviewTime,
                        ReviewComments = i.ReviewComments,
                        FinalDecision = i.FinalDecision
                    })
                    .ToListAsync();

                Console.WriteLine($"查询到 {list.Count} 条记录");

                // 转换为 DTO
                var result = list.Select(x => new InstructorHandleItem
                {
                    applyId = x.ApplyId ?? "",
                    teacherId = x.TeacherId ?? "",
                    teacherName = x.TeacherName ?? "",
                    information = x.Information ?? "",
                    applyTime = x.ApplyTime,
                    reviewTime = x.ReviewTime,
                    reviewComments = x.ReviewComments ?? "",
                    finalDecision = x.FinalDecision ?? ""
                }).ToList();

                Console.WriteLine("=== 查询导师申请列表完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询导师申请列表异常: {ex.Message}");
                return ResultHelper.Error($"获取导师申请列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量同意导师申请
        /// </summary>
        public async Task<ApiResult> BatchApproveAsync(List<string> ids)
        {
            try
            {
                Console.WriteLine("=== 开始批量同意导师申请 ===");
                Console.WriteLine($"待同意的申请ID数量: {ids?.Count ?? 0}");

                if (ids == null || ids.Count == 0)
                {
                    return ResultHelper.Error("请选择要同意的申请");
                }

                var result = await _db.Updateable<InstructorApply>()
                    .SetColumns(i => new InstructorApply
                    {
                        FinalDecision = "Y",
                        ReviewTime = DateTime.Now
                    })
                    .Where(i => ids.Contains(i.ApplyId))
                    .ExecuteCommandAsync();

                Console.WriteLine($"批量同意操作影响的行数: {result}");
                return ResultHelper.Success($"成功同意 {result} 个导师申请");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量同意操作异常: {ex.Message}");
                return ResultHelper.Error($"批量同意失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量拒绝导师申请
        /// </summary>
        public async Task<ApiResult> BatchRejectAsync(List<string> ids)
        {
            try
            {
                Console.WriteLine("=== 开始批量拒绝导师申请 ===");
                Console.WriteLine($"待拒绝的申请ID数量: {ids?.Count ?? 0}");

                if (ids == null || ids.Count == 0)
                {
                    return ResultHelper.Error("请选择要拒绝的申请");
                }

                var result = await _db.Updateable<InstructorApply>()
                    .SetColumns(i => new InstructorApply
                    {
                        FinalDecision = "N",
                        ReviewTime = DateTime.Now
                    })
                    .Where(i => ids.Contains(i.ApplyId))
                    .ExecuteCommandAsync();

                Console.WriteLine($"批量拒绝操作影响的行数: {result}");
                return ResultHelper.Success($"成功拒绝 {result} 个导师申请");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量拒绝操作异常: {ex.Message}");
                return ResultHelper.Error($"批量拒绝失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 同意单个导师申请
        /// </summary>
        public async Task<ApiResult> ApproveAsync(string id, string reviewComments, int reviewerId)
        {
            try
            {
                Console.WriteLine("=== 开始单个同意导师申请 ===");
                Console.WriteLine($"申请ID: {id}, 审核意见: {reviewComments}");

                if (string.IsNullOrEmpty(id))
                {
                    return ResultHelper.Error("申请ID不能为空");
                }

                var result = await _db.Updateable<InstructorApply>()
                    .SetColumns(i => new InstructorApply
                    {
                        FinalDecision = "Y",
                        ReviewTime = DateTime.Now,
                        ReviewComments = reviewComments
                    })
                    .Where(i => i.ApplyId == id)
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
        /// 拒绝单个导师申请
        /// </summary>
        public async Task<ApiResult> RejectAsync(string id, string reviewComments, int reviewerId)
        {
            try
            {
                Console.WriteLine("=== 开始单个拒绝导师申请 ===");
                Console.WriteLine($"申请ID: {id}, 审核意见: {reviewComments}");

                if (string.IsNullOrEmpty(id))
                {
                    return ResultHelper.Error("申请ID不能为空");
                }

                var result = await _db.Updateable<InstructorApply>()
                    .SetColumns(i => new InstructorApply
                    {
                        FinalDecision = "N",
                        ReviewTime = DateTime.Now,
                        ReviewComments = reviewComments
                    })
                    .Where(i => i.ApplyId == id)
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