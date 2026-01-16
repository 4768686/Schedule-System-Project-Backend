// 数据库课程设计（后端）/ScheduleSystemProject/back_end/Service/TeachingApplyService.cs

using AutoMapper;
using Interface;
using Model.Dto.TeachingApply;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Service
{
    // 内部专用 ResultHelper（不影响全局）
    internal static class ResultHelper
    {
        public static ApiResult Success(object data)
        {
            return new ApiResult { IsSuccess = true, Result = data, Msg = string.Empty };
        }

        public static ApiResult Success(string message)
        {
            return new ApiResult { IsSuccess = true, Result = null, Msg = message };
        }

        public static ApiResult Error(string msg)
        {
            return new ApiResult { IsSuccess = false, Result = null, Msg = msg };
        }
    }
}

    namespace Service
{
    public class TeachingApplyService : ITeachingApplyService
    {
        private readonly ISqlSugarClient _db;
        private readonly IMapper _mapper;

        public TeachingApplyService(ISqlSugarClient db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<List<CourseInfoRes>> GetAvailableCourses()
        {
            try
            {
                var courses = await _db.Queryable<Course>()
                    .Select(c => new CourseInfoRes
                    {
                        CourseId = c.CourseId,
                        Name = c.Name,
                        // 使用SqlFunc.ToString避免ToString在SQL翻译中的不兼容
                        IsSelect = SqlFunc.ToString(c.IsSelect),
                        IsExam = SqlFunc.ToString(c.IsExam),
                        Information = c.Information,
                        Credits = c.Credits,
                        CourseBeginWeek = c.CourseBeginWeek,
                        CourseEndWeek = c.CourseEndWeek
                    })
                    .OrderBy(c => c.CourseId)
                    .ToListAsync();

                return courses;
            }
            catch (Exception ex)
            {
                throw new Exception($"获取课程列表失败: {ex.Message}");
            }
        }

        public async Task<List<TeachingApplyRes>> GetTeachingApplyList(TeachingApplySearchReq searchReq)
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

                // 默认过滤：只返回当前登录教师的申请
                var currentUserId = GetCurrentUserId();
                if (!string.IsNullOrEmpty(currentUserId))
                {
                    query = query.Where((a, c, u) => a.TeacherId == currentUserId);
                }
                // 如果传入了TeacherId，则以传入值为准（例如管理员端）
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

        public async Task<ApiResult> SubmitTeachingApply(SubmitTeachingApplyReq req)
        {
            try
            {
                // 输入验证
                if (string.IsNullOrEmpty(req.TeacherId) || string.IsNullOrEmpty(req.CourseId))
                {
                    return ResultHelper.Error("教师ID和课程ID不能为空");
                }

                // 检查是否已申请该课程
                var existingApply = await _db.Queryable<UpdateClassApply>()
                    .Where(a => a.TeacherId == req.TeacherId && a.CourseId == req.CourseId && a.State == "P")
                    .FirstAsync();

                if (existingApply != null)
                {
                    return ResultHelper.Error("您已申请教授该课程，请勿重复申请");
                }

                // 验证课程是否存在
                var course = await _db.Queryable<Course>()
                    .Where(c => c.CourseId == req.CourseId)
                    .Select(c => new { c.CourseId, c.Name }) // 只选择存在的字段
                    .FirstAsync();

                if (course == null)
                {
                    return ResultHelper.Error("课程不存在");
                }

                // 验证教师是否存在
                var teacher = await _db.Queryable<Users>()
                    .Where(u => u.Id == req.TeacherId)
                    .FirstAsync();

                if (teacher == null)
                {
                    return ResultHelper.Error("教师不存在");
                }

                // 生成申请ID（修复为10位）
                var applyId = await GenerateApplyId();

                // 创建申请记录
                var apply = new UpdateClassApply
                {
                    ApplyId = applyId,
                    TeacherId = req.TeacherId,
                    CourseId = req.CourseId,
                    Information = req.Information ?? "", // 确保不为null
                    ApplyTime = DateTime.Now,
                    State = "P"
                };

                var result = await _db.Insertable(apply).ExecuteCommandAsync();

                if (result > 0)
                {
                    return ResultHelper.Success("申请提交成功");
                }
                else
                {
                    return ResultHelper.Error("申请提交失败");
                }
            }
            catch (Exception ex)
            {
                // 打印详细错误信息以便调试
                Console.WriteLine($"SubmitTeachingApply异常: {ex}");
                return ResultHelper.Error($"申请提交失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> BatchSubmitTeachingApply(BatchSubmitTeachingApplyReq req)
        {
            try
            {
                var successCount = 0;
                var failedCourses = new List<string>();

                foreach (var courseId in req.CourseIds)
                {
                    var submitReq = new SubmitTeachingApplyReq
                    {
                        TeacherId = req.TeacherId,
                        CourseId = courseId,
                        Information = req.Information
                    };

                    var result = await SubmitTeachingApply(submitReq);
                    if (result.IsSuccess)
                    {
                        successCount++;
                    }
                    else
                    {
                        failedCourses.Add(courseId);
                    }
                }

                if (successCount == req.CourseIds.Count)
                {
                    return ResultHelper.Success($"成功提交 {successCount} 个申请");
                }
                else
                {
                    return ResultHelper.Success($"成功提交 {successCount} 个申请，{failedCourses.Count} 个失败");
                }
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"批量申请失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> WithdrawTeachingApply(WithdrawTeachingApplyReq req)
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
                    return ResultHelper.Error("只能撤回处理中的申请");
                }

                var result = await _db.Deleteable<UpdateClassApply>()
                    .Where(a => a.ApplyId == req.ApplyId)
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    return ResultHelper.Success("撤回成功");
                }
                else
                {
                    return ResultHelper.Error("撤回失败");
                }
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"撤回失败: {ex.Message}");
            }
        }

        public async Task<bool> IsAlreadyApplied(string teacherId, string courseId)
        {
            try
            {
                var count = await _db.Queryable<UpdateClassApply>()
                    .Where(a => a.TeacherId == teacherId && a.CourseId == courseId && a.State == "P")
                    .CountAsync();

                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        private async Task<string> GenerateApplyId()
        {
            try
            {
                var date = DateTime.Now.ToString("yyyyMMdd"); // 8位
                
                // 查找当天最大的申请ID
                var maxId = await _db.Queryable<UpdateClassApply>()
                    .Where(a => a.ApplyId.StartsWith(date))
                    .OrderBy(a => a.ApplyId, OrderByType.Desc)
                    .Select(a => a.ApplyId)
                    .FirstAsync();

                if (string.IsNullOrEmpty(maxId))
                {
                    return $"{date}01"; // 10位：8位日期 + 2位序号
                }

                // 安全地解析序号
                if (maxId.Length >= 10)
                {
                    var sequenceStr = maxId.Substring(8, 2);
                    if (int.TryParse(sequenceStr, out int sequence))
                    {
                        sequence++;
                        if (sequence > 99)
                        {
                            throw new Exception("当天申请数量已达上限(99)");
                        }
                        return $"{date}{sequence:D2}"; // 保证2位序号
                    }
                }
                
                return $"{date}01"; // 如果解析失败，返回01
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GenerateApplyId异常: {ex}");
                throw new Exception($"生成申请ID失败: {ex.Message}");
            }
        }

        private string GetCurrentUserId()
        {
            // 这里需要从 HTTP 上下文或 JWT Token 中获取当前用户ID
            // 临时返回空字符串，实际项目中需要实现
            return "";
        }
    }
}