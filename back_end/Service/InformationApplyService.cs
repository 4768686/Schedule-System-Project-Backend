using AutoMapper;
using Interface;
using Model.Dto.InformationApply;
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
    internal static class InformationApplyHelper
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

    public class InformationApplyService : IInformationApplyService
    {
        private readonly ISqlSugarClient _db;
        private readonly IMapper _mapper;
        private readonly ILogger<InformationApplyService> _logger;

        // 允许的类型值
        private static readonly string[] AllowedTypes =
            { "通知", "公告", "新闻", "文件", "活动" };

        public InformationApplyService(
            ISqlSugarClient db,
            IMapper mapper,
            ILogger<InformationApplyService> logger)
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResult> SubmitInformationApply(InformationApplyReq req, string applicantId)
        {
            try
            {
                _logger.LogInformation("[消息申请] 用户 {applicantId} 开始提交申请", applicantId);

                // 验证输入
                if (string.IsNullOrWhiteSpace(req.Title) ||
                    string.IsNullOrWhiteSpace(req.Content))
                {
                    _logger.LogWarning("[消息申请] 用户 {applicantId} 提交失败: 标题或内容为空", applicantId);
                    return InformationApplyHelper.Error("标题和内容不能为空");
                }

                // 验证类型是否在允许范围内
                if (!AllowedTypes.Contains(req.Types))
                {
                    _logger.LogWarning("[消息申请] 用户 {applicantId} 提交失败: 无效类型 '{type}'",
                        applicantId, req.Types);
                    return InformationApplyHelper.Error($"无效的类型: {req.Types}。允许的类型: {string.Join(", ", AllowedTypes)}");
                }

                // 生成申请ID
                var applyId = await GenerateApplyId();
                _logger.LogDebug("[消息申请] 生成申请ID: {applyId}", applyId);

                // 创建申请记录
                var apply = new InformationApply
                {
                    InfoApplyId = applyId,
                    ApplicantId = applicantId,
                    ApplyTime = DateTime.Now,
                    Types = req.Types,
                    Title = req.Title,
                    Content = req.Content,
                    ApplyComment = req.ApplyComment,
                    FinalDecision = "P" // P-待审核
                };

                // 保存到数据库
                var result = await _db.Insertable(apply).ExecuteCommandAsync();

                if (result > 0)
                {
                    _logger.LogInformation("[消息申请] 用户 {applicantId} 提交成功, 申请ID: {applyId}, 标题: '{title}'",
                        applicantId, applyId, req.Title);
                    return InformationApplyHelper.Success("消息申请提交成功");
                }
                else
                {
                    _logger.LogError("[消息申请] 用户 {applicantId} 提交失败: 数据库插入操作返回0", applicantId);
                    return InformationApplyHelper.Error("消息申请提交失败");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[消息申请] 用户 {applicantId} 提交失败: {message}",
                    applicantId, ex.Message);
                return InformationApplyHelper.Error($"消息申请提交失败: {ex.Message}");
            }
        }

        public async Task<List<InformationApplyRes>> GetInformationApplyList(string applicantId)
        {
            try
            {
                _logger.LogInformation("[消息申请] 用户 {applicantId} 请求申请列表", applicantId);

                var list = await _db.Queryable<InformationApply>()
                    .Where(a => a.ApplicantId == applicantId)
                    .OrderBy(a => a.ApplyTime, OrderByType.Desc)
                    .Select(a => new InformationApplyRes
                    {
                        InfoApplyId = a.InfoApplyId,
                        ApplicantId = a.ApplicantId,
                        ApplyTime = a.ApplyTime,
                        Types = a.Types,
                        Title = a.Title,
                        Content = a.Content,
                        ApplyComment = a.ApplyComment,
                        ReviewTime = a.ReviewTime,
                        ReviewContents = a.ReviewContents,
                        FinalDecision = a.FinalDecision,
                        ReviewId = a.ReviewId,
                        StatusText = a.FinalDecision == "P" ? "待审核" :
                                    (a.FinalDecision == "Y" ? "已通过" :
                                    (a.FinalDecision == "R" ? "已拒绝" : "未知状态"))
                    })
                    .ToListAsync();

                _logger.LogInformation("[消息申请] 用户 {applicantId} 获取到 {count} 条申请记录",
                    applicantId, list.Count);

                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[消息申请] 用户 {applicantId} 获取列表失败: {message}",
                    applicantId, ex.Message);
                throw;
            }
        }

        public async Task<ApiResult> WithdrawInformationApply(string infoApplyId, string applicantId)
        {
            try
            {
                _logger.LogInformation("[消息申请] 用户 {applicantId} 尝试撤回申请 {applyId}",
                    applicantId, infoApplyId);

                var apply = await _db.Queryable<InformationApply>()
                    .Where(a => a.InfoApplyId == infoApplyId && a.ApplicantId == applicantId)
                    .FirstAsync();

                if (apply == null)
                {
                    _logger.LogWarning("[消息申请] 用户 {applicantId} 撤回失败: 申请不存在或无权操作 {applyId}",
                        applicantId, infoApplyId);
                    return InformationApplyHelper.Error("申请不存在或无权操作");
                }

                // 只能撤回待审核的申请
                if (apply.FinalDecision != "P")
                {
                    _logger.LogWarning("[消息申请] 用户 {applicantId} 撤回失败: 申请状态为 '{status}' 不可撤回 {applyId}",
                        applicantId, apply.FinalDecision, infoApplyId);
                    return InformationApplyHelper.Error("只能撤回待审核的申请");
                }

                var result = await _db.Deleteable<InformationApply>()
                    .Where(a => a.InfoApplyId == infoApplyId)
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    _logger.LogInformation("[消息申请] 用户 {applicantId} 成功撤回申请 {applyId}, 标题: '{title}'",
                        applicantId, infoApplyId, apply.Title);
                    return InformationApplyHelper.Success("撤回成功");
                }
                else
                {
                    _logger.LogError("[消息申请] 用户 {applicantId} 撤回失败: 数据库操作返回0 {applyId}",
                        applicantId, infoApplyId);
                    return InformationApplyHelper.Error("撤回失败");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[消息申请] 用户 {applicantId} 撤回失败: {message} {applyId}",
                    applicantId, ex.Message, infoApplyId);
                return InformationApplyHelper.Error($"撤回失败: {ex.Message}");
            }
        }

        // InformationApplyService.cs
        public async Task<ApiResult> BatchDeleteInformationApply(List<string> infoApplyIds, string applicantId)
        {
            try
            {
                _logger.LogInformation("[消息申请] 用户 {applicantId} 尝试批量删除申请，数量: {count}",
                    applicantId, infoApplyIds.Count);

                // 查询符合条件的申请（当前用户的且状态为已通过或已拒绝）
                var validApplies = await _db.Queryable<InformationApply>()
                    .Where(a =>
                        infoApplyIds.Contains(a.InfoApplyId) &&
                        a.ApplicantId == applicantId &&
                        (a.FinalDecision == "Y" || a.FinalDecision == "R"))
                    .ToListAsync();

                if (validApplies.Count == 0)
                {
                    _logger.LogWarning("[消息申请] 用户 {applicantId} 批量删除失败: 没有符合条件的申请", applicantId);
                    return InformationApplyHelper.Error("没有符合条件的申请可以删除");
                }

                // 获取有效的申请ID列表
                var validIds = validApplies.Select(a => a.InfoApplyId).ToList();

                // 执行批量删除
                var result = await _db.Deleteable<InformationApply>()
                    .Where(a => validIds.Contains(a.InfoApplyId))
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    _logger.LogInformation("[消息申请] 用户 {applicantId} 成功批量删除了 {count} 条申请",
                        applicantId, result);
                    return InformationApplyHelper.Success($"成功删除 {result} 条申请");
                }
                else
                {
                    _logger.LogWarning("[消息申请] 用户 {applicantId} 批量删除失败: 数据库操作未影响任何记录", applicantId);
                    return InformationApplyHelper.Error("删除失败，未找到符合条件的申请");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[消息申请] 用户 {applicantId} 批量删除失败: {message}",
                    applicantId, ex.Message);
                return InformationApplyHelper.Error($"批量删除失败: {ex.Message}");
            }
        }


        private async Task<string> GenerateApplyId()
        {
            try
            {
                var date = DateTime.Now.ToString("MMdd");
                var prefix = "IN" + date;
                int maxRetry = 5; // 最大重试次数
                int retryCount = 0;

                while (retryCount < maxRetry)
                {
                    // 查找当天最大的申请ID
                    var maxId = await _db.Queryable<InformationApply>()
                        .Where(a => a.InfoApplyId.StartsWith(prefix))
                        .OrderBy(a => a.InfoApplyId, OrderByType.Desc)
                        .Select(a => a.InfoApplyId)
                        .FirstAsync();

                    int sequence = 1;

                    if (!string.IsNullOrEmpty(maxId) && maxId.Length == 9)
                    {
                        var sequenceStr = maxId.Substring(6, 3);
                        if (int.TryParse(sequenceStr, out int existingSequence))
                        {
                            sequence = existingSequence + 1;
                        }
                    }

                    if (sequence > 999)
                    {
                        throw new Exception("当天消息申请数量已达上限(999)");
                    }

                    var newId = $"{prefix}{sequence:D3}";

                    // 检查ID是否已存在
                    bool exists = await _db.Queryable<InformationApply>()
                        .AnyAsync(a => a.InfoApplyId == newId);

                    if (!exists)
                    {
                        _logger.LogDebug("[ID生成] 生成唯一申请ID: {ID}", newId);
                        return newId;
                    }

                    _logger.LogWarning("[ID生成] 检测到重复ID {ID}，将重试生成", newId);
                    retryCount++;
                }

                throw new Exception("生成唯一ID失败，超过最大重试次数");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ID生成] 生成申请ID失败: {Message}", ex.Message);
                throw new Exception($"生成申请ID失败: {ex.Message}");
            }
        }
    }
}