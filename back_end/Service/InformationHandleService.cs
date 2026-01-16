using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AutoMapper;
using Interface;
using Microsoft.Extensions.Logging;
using Model.Dto.InformationApply;
using Model.Entitys;
using Model.Other;
using SqlSugar;

namespace Service
{
    internal static class InformationHandleHelper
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
    public class InformationHandleService : IInformationHandleService
    {
        private readonly ISqlSugarClient _db;
        private readonly IMapper _mapper;
        private readonly ILogger<InformationHandleService> _logger;

        public InformationHandleService(
            ISqlSugarClient db,
            IMapper mapper,
            ILogger<InformationHandleService> logger)
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<InformationApplyRes>> GetPendingApplications()
        {
            try
            {
                _logger.LogInformation("[消息审核] 获取待审核申请列表");
                return await _db.Queryable<InformationApply>()
                    .Where(a => a.FinalDecision == "P") // 只获取待审核的
                    .OrderBy(a => a.ApplyTime, OrderByType.Asc)
                    .Select(a => new InformationApplyRes
                    {
                        InfoApplyId = a.InfoApplyId,
                        ApplicantId = a.ApplicantId,
                        ApplyTime = a.ApplyTime,
                        Types = a.Types,
                        Title = a.Title,
                        Content = a.Content,
                        ApplyComment = a.ApplyComment,
                        StatusText = "待审核"
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[消息审核] 1获取待审核列表失败: {Message}\nStackTrace: {StackTrace}",
                    ex.Message, ex.StackTrace);
                throw;
            }
        }

        public async Task<ApiResult> ReviewApplication(InformationHandleReq req, string reviewerId)
        {
            try
            {
                _logger.LogInformation("[消息审核] 审核员 {ReviewerId} 开始审核申请 {ApplyId}",
                    reviewerId, req.InfoApplyId);
                _logger.LogDebug("[消息审核] 审核请求参数: ApplyId={ApplyId}, Decision={Decision}, CommentsLength={CommentsLength}",
                    req.InfoApplyId, req.FinalDecision, req.ReviewComments?.Length ?? 0);

                // 使用事务并处理返回结果
                var tranResult = await _db.Ado.UseTranAsync(async () =>
                {
                    _logger.LogDebug("[消息审核] 事务开始: ApplyId={ApplyId}", req.InfoApplyId);

                    // 获取申请记录
                    var apply = await _db.Queryable<InformationApply>()
                        .Where(a => a.InfoApplyId == req.InfoApplyId && a.FinalDecision == "P")
                        .FirstAsync();

                    if (apply == null)
                    {
                        _logger.LogWarning("[消息审核] 申请 {ApplyId} 不存在或已被审核", req.InfoApplyId);
                        return InformationHandleHelper.Error("申请不存在或已被审核");
                    }

                    _logger.LogDebug("[消息审核] 获取到待审核记录: Title={Title}, Type={Type}, ApplyTime={ApplyTime}",
                        apply.Title, apply.Types, apply.ApplyTime);

                    // 更新审核信息
                    apply.ReviewId = reviewerId;
                    apply.ReviewTime = DateTime.Now;
                    apply.FinalDecision = req.FinalDecision;
                    apply.ReviewContents = req.ReviewComments;

                    // 更新数据库 - FIXED: 添加主键条件
                    var updateResult = await _db.Updateable(apply)
                        .Where(a => a.InfoApplyId == apply.InfoApplyId) // 关键修复：添加主键条件
                        .ExecuteCommandAsync();

                    if (updateResult <= 0)
                    {
                        _logger.LogError("[消息审核] 更新申请 {ApplyId} 失败", req.InfoApplyId);
                        return InformationHandleHelper.Error("审核失败");
                    }

                    _logger.LogInformation("[消息审核] 申请 {ApplyId} 更新成功", req.InfoApplyId);

                    // 审核通过时创建信息记录
                    if (req.FinalDecision == "Y")
                    {
                        var info = new Information
                        {
                            InfoId = GenerateInfoId(),
                            Types = apply.Types,
                            Title = apply.Title,
                            Content = apply.Content,
                            PublishTime = DateTime.Now
                        };

                        var insertResult = await _db.Insertable(info).ExecuteCommandAsync();

                        if (insertResult <= 0)
                        {
                            _logger.LogError("[消息审核] 创建信息记录失败 {ApplyId}", req.InfoApplyId);
                            throw new Exception("创建信息记录失败");
                        }

                        _logger.LogInformation("[审计] 信息发布: ApplyId={ApplyId}, Title={Title}, Type={Type}",
                            req.InfoApplyId, apply.Title, apply.Types);
                    }

                    _logger.LogInformation("[消息审核] 申请 {ApplyId} 审核成功，结果: {Decision}",
                        req.InfoApplyId, req.FinalDecision == "Y" ? "通过" : "拒绝");

                    return InformationHandleHelper.Success("审核成功");
                });

                // 处理事务结果
                if (tranResult.IsSuccess)
                {
                    return tranResult.Data; // 返回事务中创建的 ApiResult
                }
                else
                {
                    _logger.LogError(tranResult.ErrorException,
                        "[消息审核] 事务执行失败: {Message}\nStackTrace: {StackTrace}",
                        tranResult.ErrorMessage, tranResult.ErrorException?.StackTrace);
                    return InformationHandleHelper.Error($"事务失败: {tranResult.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[消息审核] 审核申请 {ApplyId} 失败: {Message}\nStackTrace: {StackTrace}",
                    req.InfoApplyId, ex.Message, ex.StackTrace);
                return InformationHandleHelper.Error($"审核失败: {ex.Message}");
            }
        }

        public async Task<ApiResult> BulkDeleteReviewedApplications(List<string> applyIds)
        {
            try
            {
                _logger.LogInformation("[消息清理] 批量删除已审核记录: 总数={TotalCount}", applyIds.Count);

                // 记录采样ID用于调试（最多5个）
                var sampleIds = applyIds.Take(5).ToList();
                _logger.LogDebug("[消息清理] 删除记录采样: SampleIds={SampleIds}", string.Join(",", sampleIds));

                // 只允许删除已审核的记录
                var result = await _db.Deleteable<InformationApply>()
                    .Where(a => applyIds.Contains(a.InfoApplyId) &&
                                (a.FinalDecision == "Y" || a.FinalDecision == "R"))
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    _logger.LogInformation("[消息清理] 成功删除 {SuccessCount}/{TotalCount} 条记录",
                        result, applyIds.Count);
                    return InformationHandleHelper.Success($"成功删除 {result} 条记录");
                }

                _logger.LogWarning("[消息清理] 没有符合条件的记录被删除");
                return InformationHandleHelper.Error("没有符合条件的记录被删除");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[消息清理] 批量删除失败: {Message}\nStackTrace: {StackTrace}",
                    ex.Message, ex.StackTrace);
                return InformationHandleHelper.Error($"批量删除失败: {ex.Message}");
            }
        }

        private static readonly Random _globalRandom = new Random();
        private static readonly object _globalLock = new object();

        private string GenerateInfoId()
        {
            // 获取当前时间并格式化为年月日时分秒毫秒（17位）
            var timestamp = DateTime.Now.ToString("MMdd");

            // 生成线程安全的随机数（4位）
            int randomNum;
            lock (_globalLock)
            {
                randomNum = _globalRandom.Next(1000, 9999); // 范围:1000-9999
            }

            // 组合成唯一ID
            var newId = $"IN{timestamp}{randomNum}";
            _logger.LogDebug("[ID生成] 新信息ID: {InfoId}", newId);
            return newId;
        }
    }
}