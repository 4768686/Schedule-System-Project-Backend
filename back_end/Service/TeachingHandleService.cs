// 数据库课程设计（后端）/ScheduleSystemProject/back_end/Service/TeachingHandleService.cs

using AutoMapper;
using Interface;
using Model.Dto.TeachingApply;
using Model.Dto.TeachingHandle;
using Model.Entitys;
using Model.Other;
using SqlSugar;

namespace Service
{
    public class TeachingHandleService : ITeachingHandleService
    {
        private readonly ISqlSugarClient _db;
        private readonly IMapper _mapper;

        public TeachingHandleService(ISqlSugarClient db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<List<TeachingApplyRes>> GetPendingApplyList(TeachingHandleSearchReq searchReq)
        {
            try
            {
                var query = _db.Queryable<UpdateClassApply>()
                    .LeftJoin<Course>((a, c) => a.CourseId == c.CourseId)
                    .LeftJoin<Users>((a, c, u) => a.TeacherId == u.Id);

                // 添加搜索条件
                if (!string.IsNullOrEmpty(searchReq.ApplyId))
                {
                    query = query.Where((a, c, u) => a.ApplyId.Contains(searchReq.ApplyId));
                }

                if (!string.IsNullOrEmpty(searchReq.TeacherId))
                {
                    query = query.Where((a, c, u) => a.TeacherId == searchReq.TeacherId);
                }

                if (!string.IsNullOrEmpty(searchReq.CourseId))
                {
                    query = query.Where((a, c, u) => a.CourseId.Contains(searchReq.CourseId));
                }

                if (!string.IsNullOrEmpty(searchReq.State))
                {
                    query = query.Where((a, c, u) => a.State == searchReq.State);
                }

                var result = await query
                    .OrderBy((a, c, u) => a.ApplyTime, OrderByType.Desc)
                    .Select((a, c, u) => new TeachingApplyRes
                    {
                        ApplyId = a.ApplyId,
                        TeacherId = a.TeacherId,
                        TeacherName = u.Name,
                        CourseId = a.CourseId,
                        CourseName = c.Name,
                        ApplyTime = a.ApplyTime,
                        Information = a.Information,
                        ReviewTime = a.ReviewTime,
                        ReviewComments = a.ReviewComments,
                        State = a.State,
                        StateText = a.State == "Y" ? "已同意" : a.State == "N" ? "已拒绝" : "处理中"
                    })
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"获取申请列表失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> ApproveTeachingApply(ApproveTeachingApplyReq req)
        {
            try
            {
                var apply = await _db.Queryable<UpdateClassApply>()
                    .Where(a => a.ApplyId == req.ApplyId)
                    .FirstAsync();

                if (apply == null)
                {
                    return ResultHelper.Error("申请不存在");
                }

                if (apply.State != "P")
                {
                    return ResultHelper.Error("该申请已被处理");
                }

                var result = await _db.Updateable<UpdateClassApply>()
                    .SetColumns(a => new UpdateClassApply
                    {
                        State = "Y",
                        ReviewTime = DateTime.Now,
                        ReviewComments = req.ReviewComments
                    })
                    .Where(a => a.ApplyId == req.ApplyId)
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    return ResultHelper.Success("审核通过");
                }
                else
                {
                    return ResultHelper.Error("审核失败");
                }
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"审核失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> RejectTeachingApply(RejectTeachingApplyReq req)
        {
            try
            {
                var apply = await _db.Queryable<UpdateClassApply>()
                    .Where(a => a.ApplyId == req.ApplyId)
                    .FirstAsync();

                if (apply == null)
                {
                    return ResultHelper.Error("申请不存在");
                }

                if (apply.State != "P")
                {
                    return ResultHelper.Error("该申请已被处理");
                }

                var result = await _db.Updateable<UpdateClassApply>()
                    .SetColumns(a => new UpdateClassApply
                    {
                        State = "N",
                        ReviewTime = DateTime.Now,
                        ReviewComments = req.ReviewComments
                    })
                    .Where(a => a.ApplyId == req.ApplyId)
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    return ResultHelper.Success("申请已拒绝");
                }
                else
                {
                    return ResultHelper.Error("处理失败");
                }
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"处理失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> BatchApproveTeachingApply(BatchProcessTeachingApplyReq req)
        {
            try
            {
                var successCount = 0;
                var failedCount = 0;

                foreach (var applyId in req.ApplyIds)
                {
                    var approveReq = new ApproveTeachingApplyReq
                    {
                        ApplyId = applyId,
                        ReviewComments = req.ReviewComments
                    };

                    var result = await ApproveTeachingApply(approveReq);
                    if (result.IsSuccess)
                    {
                        successCount++;
                    }
                    else
                    {
                        failedCount++;
                    }
                }

                return ResultHelper.Success($"批量处理完成：成功 {successCount} 个，失败 {failedCount} 个");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"批量处理失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> BatchRejectTeachingApply(BatchProcessTeachingApplyReq req)
        {
            try
            {
                var successCount = 0;
                var failedCount = 0;

                foreach (var applyId in req.ApplyIds)
                {
                    var rejectReq = new RejectTeachingApplyReq
                    {
                        ApplyId = applyId,
                        ReviewComments = req.ReviewComments
                    };

                    var result = await RejectTeachingApply(rejectReq);
                    if (result.IsSuccess)
                    {
                        successCount++;
                    }
                    else
                    {
                        failedCount++;
                    }
                }

                return ResultHelper.Success($"批量处理完成：成功 {successCount} 个，失败 {failedCount} 个");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"批量处理失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> DeleteTeachingApply(DeleteTeachingApplyReq req)
        {
            try
            {
                var result = await _db.Deleteable<UpdateClassApply>()
                    .Where(a => a.ApplyId == req.ApplyId)
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    return ResultHelper.Success("删除成功");
                }
                else
                {
                    return ResultHelper.Error("删除失败，记录不存在");
                }
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"删除失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> BatchDeleteTeachingApply(BatchDeleteTeachingApplyReq req)
        {
            try
            {
                var result = await _db.Deleteable<UpdateClassApply>()
                    .Where(a => req.ApplyIds.Contains(a.ApplyId))
                    .ExecuteCommandAsync();

                return ResultHelper.Success($"成功删除 {result} 条记录");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"批量删除失败: {ex.Message}");
            }
        }
    }
}