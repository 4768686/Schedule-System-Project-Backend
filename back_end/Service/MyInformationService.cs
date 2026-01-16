using AutoMapper;
using Interface;
using Model.Dto.MyInformation;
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
    internal static class MyInformationServiceHelper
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

    public class MyInformationService : IMyInformationService
    {
        private readonly ISqlSugarClient _db;
        private readonly IMapper _mapper;
        private readonly ILogger<MyInformationService> _logger;

        // 定义有效的消息类型（中文名称）
        private static readonly string[] ValidTypes = { "通知", "公告", "新闻", "文件", "活动" };

        public MyInformationService(
            ISqlSugarClient db,
            IMapper mapper,
            ILogger<MyInformationService> logger)
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResult> GetMyInformations(string? types = null,
                                                     DateTime? startTime = null,
                                                     int page = 1,
                                                     int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("开始查询消息，参数: types={Types}, startTime={StartTime}, page={Page}, pageSize={PageSize}",
                    types, startTime, page, pageSize);

                // 确保分页参数有效
                page = page < 1 ? 1 : page;
                pageSize = pageSize < 1 ? 10 : pageSize;

                // 构建基础查询（按发布时间降序）
                var query = _db.Queryable<Information>()
                    .OrderBy(i => i.PublishTime, OrderByType.Desc);

                // 添加类型过滤条件
                if (!string.IsNullOrWhiteSpace(types))
                {
                    var typeList = types.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(t => t.Trim())
                                        .ToList();

                    if (typeList.Any())
                    {
                        // 类型白名单验证
                        var invalidTypes = typeList.Except(ValidTypes).ToList();
                        if (invalidTypes.Any())
                        {
                            _logger.LogWarning("包含无效的消息类型: {InvalidTypes}", string.Join(", ", invalidTypes));
                            return MyInformationServiceHelper.Error($"包含无效的消息类型: {string.Join(", ", invalidTypes)}");
                        }

                        query = query.Where(i => typeList.Contains(i.Types));
                        _logger.LogInformation("添加类型过滤: {TypeList}", string.Join(", ", typeList));
                    }
                }

                // 添加开始时间过滤
                if (startTime.HasValue)
                {
                    // 时间范围限制（最多查询1年内的数据）
                    if (startTime.Value < DateTime.Now.AddYears(-1))
                    {
                        _logger.LogWarning("时间范围超出限制: {StartTime}", startTime.Value);
                        return MyInformationServiceHelper.Error("时间范围不能超过1年");
                    }

                    query = query.Where(i => i.PublishTime >= startTime.Value);
                    _logger.LogInformation("添加开始时间过滤: {StartTime}", startTime.Value);
                }

                // 执行分页查询
                RefAsync<int> totalCount = 0;
                var Informations = await query.ToPageListAsync(page, pageSize, totalCount);
                _logger.LogInformation("查询到 {Count} 条消息, 总记录数: {TotalCount}",
                                      Informations.Count, totalCount.Value);

                var result = Informations.Select(i => new MyInformationRes
                {
                    InfoId = i.InfoId,
                    Types = i.Types,
                    Title = i.Title,
                    Content = i.Content,
                    PublishTime = i.PublishTime
                }).ToList();

                // 返回分页结果
                return MyInformationServiceHelper.Success(new
                {
                    data = result,
                    total = totalCount.Value,
                    page,
                    pageSize
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查询消息失败: {Message}", ex.Message);
                return MyInformationServiceHelper.Error($"查询失败: {ex.Message}");
            }
        }
    }
}