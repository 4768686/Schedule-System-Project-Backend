using Interface;
using Model.Dto.UpdateClass;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System.Linq;

namespace Service
{
    public class UpdateClassService : IUpdateClassService
    {
        private readonly ISqlSugarClient _db;

        public UpdateClassService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取授课申请列表
        /// </summary>
        public async Task<ApiResult> GetUpdateClassListAsync(UpdateClassHandleSearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== 开始查询授课申请列表 ===");
                Console.WriteLine($"搜索参数: ApplyId={searchParams.ApplyId}, TeacherId={searchParams.TeacherId}, CourseId={searchParams.CourseId}, State={searchParams.State}");

                // 使用SqlSugar实体查询
                var query = _db.Queryable<UpdateClassApply>();
                
                // 打印生成的SQL
                var generateSql = query.ToSqlString();
                Console.WriteLine($"SqlSugar生成的SQL: {generateSql}");

                // 构建查询条件
                if (!string.IsNullOrEmpty(searchParams.ApplyId))
                {
                    query = query.Where(u => u.ApplyId == searchParams.ApplyId);
                }

                if (!string.IsNullOrEmpty(searchParams.TeacherId))
                {
                    query = query.Where(u => u.TeacherId == searchParams.TeacherId);
                }

                if (!string.IsNullOrEmpty(searchParams.CourseId))
                {
                    query = query.Where(u => u.CourseId == searchParams.CourseId);
                }

                if (!string.IsNullOrEmpty(searchParams.State))
                {
                    query = query.Where(u => u.State == searchParams.State);
                }

                if (searchParams.StartDate.HasValue)
                {
                    query = query.Where(u => u.ApplyTime >= searchParams.StartDate.Value);
                }

                if (searchParams.EndDate.HasValue)
                {
                    query = query.Where(u => u.ApplyTime <= searchParams.EndDate.Value);
                }

                var finalSql = query.ToSqlString();
                Console.WriteLine($"最终查询SQL: {finalSql}");

                var updateClassApplies = await query.OrderByDescending(u => u.ApplyTime).ToListAsync();
                Console.WriteLine($"实体查询结果数量: {updateClassApplies.Count}");

                if (updateClassApplies.Count > 0)
                {
                    var first = updateClassApplies[0];
                    Console.WriteLine($"第一条实体数据: ApplyId='{first.ApplyId}', TeacherId='{first.TeacherId}', CourseId='{first.CourseId}', State='{first.State}'");
                }

                // 转换为 DTO
                var result = updateClassApplies.Select(u => new UpdateClassHandleItem
                {
                    applyId = u.ApplyId ?? "",
                    teacherId = u.TeacherId ?? "",
                    courseId = u.CourseId ?? "",
                    applyTime = u.ApplyTime,
                    information = u.Information ?? "",
                    reviewTime = u.ReviewTime,
                    reviewComments = u.ReviewComments ?? "",
                    state = u.State ?? "",
                    // TODO: 可以在这里添加关联查询获取教师姓名和课程名称
                    teacherName = "",
                    courseName = ""
                }).ToList();

                Console.WriteLine($"DTO转换结果数量: {result.Count}");
                if (result.Count > 0)
                {
                    var firstDto = result[0];
                    Console.WriteLine($"第一条DTO数据: applyId='{firstDto.applyId}', teacherId='{firstDto.teacherId}', courseId='{firstDto.courseId}', state='{firstDto.state}'");
                }

                Console.WriteLine("=== 查询授课申请列表完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询授课申请列表异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取授课申请列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量同意授课申请
        /// </summary>
        public async Task<ApiResult> BatchApproveAsync(List<string> ids)
        {
            try
            {
                Console.WriteLine("=== 开始批量同意授课申请 ===");
                Console.WriteLine($"待同意的申请ID数量: {ids?.Count ?? 0}");
                Console.WriteLine($"申请ID列表: {string.Join(", ", ids ?? new List<string>())}");

                if (ids == null || ids.Count == 0)
                {
                    Console.WriteLine("错误: 没有选择要同意的授课申请");
                    return ResultHelper.Error("请选择要同意的授课申请");
                }

                // 先检查这些记录是否存在
                var existingRecords = await _db.Queryable<UpdateClassApply>()
                    .Where(u => ids.Contains(u.ApplyId))
                    .Select(u => new { u.ApplyId, u.TeacherId, u.CourseId, u.State })
                    .ToListAsync();
                
                Console.WriteLine($"找到的现有记录数量: {existingRecords.Count}");
                foreach (var record in existingRecords)
                {
                    Console.WriteLine($"现有记录: ApplyId={record.ApplyId}, TeacherId={record.TeacherId}, CourseId={record.CourseId}, State={record.State}");
                }

                var updateBuilder = _db.Updateable<UpdateClassApply>()
                    .SetColumns(u => new UpdateClassApply
                    {
                        State = "Y",
                        ReviewTime = DateTime.Now
                    })
                    .Where(u => ids.Contains(u.ApplyId));

                // 打印生成的SQL
                var updateSql = updateBuilder.ToSql();
                Console.WriteLine($"生成的更新SQL: {updateSql}");

                var result = await updateBuilder.ExecuteCommandAsync();
                Console.WriteLine($"更新操作影响的行数: {result}");

                if (result > 0)
                {
                    Console.WriteLine("=== 批量同意操作成功 ===");
                    return ResultHelper.Success($"成功同意 {result} 个授课申请");
                }
                else
                {
                    Console.WriteLine("警告: 更新操作没有影响任何行");
                    return ResultHelper.Error("没有找到可更新的授课申请记录");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量同意操作异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"批量同意失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量拒绝授课申请
        /// </summary>
        public async Task<ApiResult> BatchRejectAsync(List<string> ids)
        {
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    return ResultHelper.Error("请选择要拒绝的授课申请");
                }

                var result = await _db.Updateable<UpdateClassApply>()
                    .SetColumns(u => new UpdateClassApply
                    {
                        State = "N",
                        ReviewTime = DateTime.Now
                    })
                    .Where(u => ids.Contains(u.ApplyId))
                    .ExecuteCommandAsync();

                return ResultHelper.Success($"成功拒绝 {result} 个授课申请");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"批量拒绝失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 同意单个授课申请
        /// </summary>
        public async Task<ApiResult> ApproveAsync(string id, string reviewComments, int reviewerId)
        {
            try
            {
                Console.WriteLine("=== 开始单个同意授课申请 ===");
                Console.WriteLine($"申请ID: {id}");
                Console.WriteLine($"审核意见: {reviewComments}");
                Console.WriteLine($"审核人ID: {reviewerId}");

                if (string.IsNullOrEmpty(id))
                {
                    Console.WriteLine("错误: 申请ID为空");
                    return ResultHelper.Error("申请ID不能为空");
                }

                // 先检查记录是否存在
                var existingRecord = await _db.Queryable<UpdateClassApply>()
                    .Where(u => u.ApplyId == id)
                    .Select(u => new { u.ApplyId, u.TeacherId, u.CourseId, u.State })
                    .FirstAsync();

                if (existingRecord != null)
                {
                    Console.WriteLine($"找到现有记录: ApplyId={existingRecord.ApplyId}, TeacherId={existingRecord.TeacherId}, CourseId={existingRecord.CourseId}, State={existingRecord.State}");
                }
                else
                {
                    Console.WriteLine("警告: 未找到对应的授课申请记录");
                }

                var updateBuilder = _db.Updateable<UpdateClassApply>()
                    .SetColumns(u => new UpdateClassApply
                    {
                        State = "Y",
                        ReviewTime = DateTime.Now,
                        ReviewComments = reviewComments
                    })
                    .Where(u => u.ApplyId == id);

                var updateSql = updateBuilder.ToSql();
                Console.WriteLine($"生成的更新SQL: {updateSql}");

                var result = await updateBuilder.ExecuteCommandAsync();
                Console.WriteLine($"更新操作影响的行数: {result}");

                if (result > 0)
                {
                    Console.WriteLine("=== 单个同意操作成功 ===");
                    return ResultHelper.Success("同意成功");
                }
                else
                {
                    Console.WriteLine("警告: 更新操作没有影响任何行");
                    return ResultHelper.Error("授课申请不存在或已被处理");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"单个同意操作异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"同意失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 拒绝单个授课申请
        /// </summary>
        public async Task<ApiResult> RejectAsync(string id, string reviewComments, int reviewerId)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return ResultHelper.Error("申请ID不能为空");
                }

                var result = await _db.Updateable<UpdateClassApply>()
                    .SetColumns(u => new UpdateClassApply
                    {
                        State = "N",
                        ReviewTime = DateTime.Now,
                        ReviewComments = reviewComments
                    })
                    .Where(u => u.ApplyId == id)
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    return ResultHelper.Success("拒绝成功");
                }
                else
                {
                    return ResultHelper.Error("授课申请不存在或已被处理");
                }
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"拒绝失败: {ex.Message}");
            }
        }
    }
}