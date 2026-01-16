using AutoMapper;
using Interface;
using Model.Dto.DeferredApply;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Service
{
    // 内部专用 ResultHelper（不影响全局）
    internal static class DeferredApplyResultHelper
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

    public class DeferredApplyService : IDeferredApplyService
    {
        private readonly ISqlSugarClient _db;
        private readonly IMapper _mapper;
        private readonly ILogger<DeferredApplyService> _logger;

        public DeferredApplyService(ISqlSugarClient db, IMapper mapper, ILogger<DeferredApplyService> logger)
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResult> SubmitDeferredApply(SubmitDeferredApplyReq req)
        {
            try
            {
                _logger.LogInformation("SubmitDeferredApply start, StudentId={StudentId}, CourseId={CourseId}", req.StudentId, req.CourseId);

                // 检查是否已经申请过该课程的缓考
                var existingApply = await _db.Queryable<ExamDelayApply>()
                    .Where(a => SqlFunc.Trim(a.StudentId) == req.StudentId 
                               && SqlFunc.Trim(a.CourseId) == req.CourseId)
                    .FirstAsync();

                if (existingApply != null)
                {
                    _logger.LogWarning("学生{StudentId}已经申请过课程{CourseId}的缓考", req.StudentId, req.CourseId);
                    return DeferredApplyResultHelper.Error("您已经申请过该课程的缓考，请勿重复申请");
                }

                // 生成申请ID
                var applyId = await GenerateApplyId();
                _logger.LogInformation("生成缓考申请ID: {ApplyId}", applyId);

                // 创建缓考申请记录
                var applyEntity = new ExamDelayApply
                {
                    ApplyId = applyId,
                    StudentId = req.StudentId,
                    CourseId = req.CourseId,
                    Information = req.Information,
                    ApplyDate = DateTime.Now,
                    State = "P" // P-待审核
                };

                var result = await _db.Insertable(applyEntity).ExecuteCommandAsync();
                
                if (result > 0)
                {
                    _logger.LogInformation("缓考申请提交成功, ApplyId={ApplyId}", applyId);
                    
                    var response = new SubmitDeferredApplyRes
                    {
                        ApplyId = applyId,
                        Message = "缓考申请提交成功，请等待审核"
                    };
                    
                    return DeferredApplyResultHelper.Success(response);
                }
                else
                {
                    _logger.LogError("缓考申请提交失败, 数据库插入返回0");
                    return DeferredApplyResultHelper.Error("缓考申请提交失败");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SubmitDeferredApply异常: {Message}", ex.Message);
                return DeferredApplyResultHelper.Error($"缓考申请提交失败: {ex.Message}");
            }
        }

        public async Task<List<DeferredApplyRes>> GetMyDeferredApplies(string studentId)
        {
            try
            {
                _logger.LogInformation("GetMyDeferredApplies start, studentId={StudentId}", studentId);

                var applies = await _db.Queryable<ExamDelayApply>()
                    .LeftJoin<Course>((a, c) => SqlFunc.Trim(a.CourseId) == SqlFunc.Trim(c.CourseId))
                    .Where((a, c) => SqlFunc.Trim(a.StudentId) == studentId)
                    .OrderBy((a, c) => a.ApplyDate, OrderByType.Desc)
                    .Select((a, c) => new DeferredApplyRes
                    {
                        ApplyId = SqlFunc.Trim(a.ApplyId),
                        StudentId = SqlFunc.Trim(a.StudentId),
                        CourseId = SqlFunc.Trim(a.CourseId),
                        CourseName = c.Name,
                        ApplyDate = a.ApplyDate,
                        Information = a.Information,
                        ReviewTime = a.ReviewTime,
                        ReviewComments = a.ReviewComments,
                        State = SqlFunc.Trim(a.State),
                        StateDescription = SqlFunc.IIF(SqlFunc.Trim(a.State) == "P", "待审核",
                                          SqlFunc.IIF(SqlFunc.Trim(a.State) == "A", "已通过", "已拒绝"))
                    })
                    .ToListAsync();

                _logger.LogInformation("GetMyDeferredApplies end, studentId={StudentId}, count={Count}", studentId, applies.Count);
                return applies;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取缓考申请列表失败, studentId={StudentId}", studentId);
                throw new Exception($"获取缓考申请列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 生成缓考申请ID
        /// </summary>
        /// <returns></returns>
        private async Task<string> GenerateApplyId()
        {
            try
            {
                var date = DateTime.Now.ToString("yyyyMMdd"); // 8位
                var maxId = await _db.Queryable<ExamDelayApply>()
                    .Where(a => a.ApplyId.StartsWith(date))
                    .OrderBy(a => a.ApplyId, OrderByType.Desc)
                    .Select(a => a.ApplyId)
                    .FirstAsync();

                if (string.IsNullOrEmpty(maxId))
                {
                    return $"{date}01"; // 10位：8位日期 + 2位序号
                }

                if (maxId.Length >= 10)
                {
                    var sequenceStr = maxId.Substring(8, 2);
                    if (int.TryParse(sequenceStr, out int sequence))
                    {
                        sequence++;
                        if (sequence > 99)
                        {
                            throw new Exception("当天缓考申请数量已达上限(99)");
                        }
                        return $"{date}{sequence:D2}"; // 保证2位序号
                    }
                }
                return $"{date}01"; // 如果解析失败，返回01
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GenerateApplyId异常: {Message}", ex.Message);
                throw new Exception($"生成申请ID失败: {ex.Message}");
            }
        }
    }
}
