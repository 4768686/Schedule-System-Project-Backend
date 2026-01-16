// MajorInfoService.cs
using AutoMapper;
using Interface;
using Microsoft.Extensions.Logging; // 添加日志命名空间
using Model.Dto.MajorInfo;
using Model.Entitys;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service
{
    public class MajorInfoService : IMajorInfoService
    {
        private readonly ISqlSugarClient _db;
        private readonly IMapper _mapper;
        private readonly ILogger<MajorInfoService> _logger; // 添加日志字段

        public MajorInfoService(
            ISqlSugarClient db,
            IMapper mapper,
            ILogger<MajorInfoService> logger) // 注入日志服务
        {
            _db = db;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<MajorInfoRes>> GetMajorList()
        {
            _logger.LogInformation("获取专业列表");

            try
            {
                var majors = await _db.Queryable<MajorInfo>()
                    .Select(m => new MajorInfoRes
                    {
                        MajorId = m.MajorId,
                        MajorName = m.MajorName
                    })
                    .ToListAsync();

                _logger.LogInformation("成功获取专业列表，数量: {Count}", majors.Count);
                return majors;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取专业列表失败");
                throw;
            }
        }
    }
}