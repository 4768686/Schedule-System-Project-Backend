using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.Competition;
using Model.Other;
using WebAPI.Controllers;
using SqlSugar;
using Model.Entitys;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompetitionController : BaseController
    {
        private readonly ICompetitionService _competitionService;
        private readonly ISqlSugarClient _db;

        public CompetitionController(ICompetitionService competitionService, ISqlSugarClient db)
        {
            _competitionService = competitionService;
            _db = db;
        }

        /// <summary>
        /// 获取竞赛申请列表
        /// </summary>
        /// <param name="contestId">竞赛ID</param>
        /// <param name="name">竞赛名称</param>
        /// <param name="grade">竞赛等级</param>
        /// <param name="state">处理状态</param>
        /// <returns>竞赛列表</returns>
        [HttpGet("list")]
        public async Task<ApiResult> GetCompetitionList(
            [FromQuery] string? contestId,
            [FromQuery] string? name,
            [FromQuery] string? grade,
            [FromQuery] string? state)
        {
            var searchParams = new CompetitionHandleSearchParams
            {
                ContestId = contestId,
                Name = name,
                Grade = grade,
                State = state
            };

            return await _competitionService.GetCompetitionListAsync(searchParams);
        }

        /// <summary>
        /// 测试方法 - 验证实体映射和数据查询
        /// </summary>
        [HttpGet("test")]
        public async Task<ApiResult> TestQuery()
        {
            try
            {
                Console.WriteLine("=== 开始全面测试竞赛数据 ===");
                var testResults = new Dictionary<string, object>();

                // 测试1: 数据库连接测试
                try
                {
                    var connectionTest = await _db.Ado.GetIntAsync("SELECT 1 FROM DUAL");
                    testResults["ConnectionTest"] = "SUCCESS";
                    Console.WriteLine("数据库连接测试: 成功");
                }
                catch (Exception connEx)
                {
                    testResults["ConnectionTest"] = $"FAILED: {connEx.Message}";
                    Console.WriteLine($"数据库连接测试失败: {connEx.Message}");
                }

                // 测试2: 表存在性检查
                try
                {
                    var tableExistsQuery = @"SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = 'CONTEST'";
                    var tableExists = await _db.Ado.GetIntAsync(tableExistsQuery);
                    
                    var schemaTableQuery = @"SELECT COUNT(*) FROM ALL_TABLES WHERE OWNER = 'SCHEDULE' AND TABLE_NAME = 'CONTEST'";
                    var schemaTableExists = await _db.Ado.GetIntAsync(schemaTableQuery);
                    
                    testResults["TableExistsCheck"] = new
                    {
                        CurrentUserTable = tableExists > 0,
                        ScheduleSchemaTable = schemaTableExists > 0
                    };
                    
                    Console.WriteLine($"表存在性检查: 当前用户下={tableExists > 0}, SCHEDULE模式下={schemaTableExists > 0}");
                }
                catch (Exception tableEx)
                {
                    testResults["TableExistsCheck"] = $"FAILED: {tableEx.Message}";
                    Console.WriteLine($"表存在性检查失败: {tableEx.Message}");
                }

                // 测试3: 直接SQL查询总数
                try
                {
                    var countSql = "SELECT COUNT(*) FROM SCHEDULE.CONTEST";
                    var totalCount = await _db.Ado.GetIntAsync(countSql);
                    testResults["DirectSqlCount"] = totalCount;
                    Console.WriteLine($"直接SQL查询总记录数: {totalCount}");
                }
                catch (Exception countEx)
                {
                    testResults["DirectSqlCount"] = $"FAILED: {countEx.Message}";
                    Console.WriteLine($"直接SQL计数失败: {countEx.Message}");
                }

                // 测试4: SqlSugar实体查询
                try
                {
                    var entityQuery = _db.Queryable<Contest>();
                    var generateSql = entityQuery.ToSqlString();
                    Console.WriteLine($"SqlSugar生成的SQL: {generateSql}");
                    
                    var contestEntities = await entityQuery.Take(3).ToListAsync();
                    var entityData = contestEntities.Select(c => new
                    {
                        ContestId = c.ContestId ?? "",
                        Name = c.Name ?? "",
                        Grade = c.Grade ?? "",
                        State = c.State ?? "",
                        Numbers = c.Numbers,
                        CreateTime = c.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")
                    }).ToList();
                    
                    testResults["EntityQuery"] = new
                    {
                        Count = contestEntities.Count,
                        GeneratedSql = generateSql,
                        Data = entityData
                    };
                    
                    Console.WriteLine($"SqlSugar实体查询结果数量: {contestEntities.Count}");
                }
                catch (Exception entityEx)
                {
                    testResults["EntityQuery"] = $"FAILED: {entityEx.Message}";
                    Console.WriteLine($"SqlSugar实体查询失败: {entityEx.Message}");
                }

                // 测试5: 直接SQL查询样本数据
                try
                {
                    var sampleSql = @"SELECT CONTEST_ID, NAME, GRADE, STATE, NUMBERS, CREATE_TIME 
                                    FROM SCHEDULE.CONTEST 
                                    WHERE ROWNUM <= 3 
                                    ORDER BY CREATE_TIME DESC";
                    
                    var sampleData = await _db.Ado.GetDataTableAsync(sampleSql);
                    var sqlData = new List<object>();
                    
                    for (int i = 0; i < sampleData.Rows.Count; i++)
                    {
                        var row = sampleData.Rows[i];
                        sqlData.Add(new
                        {
                            ContestId = row["CONTEST_ID"]?.ToString() ?? "",
                            Name = row["NAME"]?.ToString() ?? "",
                            Grade = row["GRADE"]?.ToString() ?? "",
                            State = row["STATE"]?.ToString() ?? "",
                            Numbers = Convert.ToInt32(row["NUMBERS"] ?? 0),
                            CreateTime = row["CREATE_TIME"]?.ToString() ?? ""
                        });
                    }
                    
                    testResults["DirectSqlSample"] = new
                    {
                        Count = sampleData.Rows.Count,
                        Data = sqlData
                    };
                    
                    Console.WriteLine($"直接SQL样本查询结果数量: {sampleData.Rows.Count}");
                }
                catch (Exception sqlEx)
                {
                    testResults["DirectSqlSample"] = $"FAILED: {sqlEx.Message}";
                    Console.WriteLine($"直接SQL样本查询失败: {sqlEx.Message}");
                }

                Console.WriteLine("=== 全面测试完成 ===");
                
                return ResultHelper.Success(new
                {
                    Message = "综合测试完成",
                    TestResults = testResults,
                    TestTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"测试过程异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"测试失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量同意竞赛申请
        /// </summary>
        /// <param name="params">批量操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchApprove")]
        public async Task<ApiResult> BatchApprove([FromBody] CompetitionBatchParams @params)
        {
            return await _competitionService.BatchApproveAsync(@params.Ids);
        }

        /// <summary>
        /// 批量拒绝竞赛申请
        /// </summary>
        /// <param name="params">批量操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchReject")]
        public async Task<ApiResult> BatchReject([FromBody] CompetitionBatchParams @params)
        {
            return await _competitionService.BatchRejectAsync(@params.Ids);
        }



        /// <summary>
        /// 同意单个竞赛申请
        /// </summary>
        /// <param name="params">单个操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("approve")]
        public async Task<ApiResult> Approve([FromBody] CompetitionSingleParams @params)
        {
            return await _competitionService.ApproveAsync(@params.Id, @params.ReviewComments, @params.ReviewerId);
        }

        /// <summary>
        /// 拒绝单个竞赛申请
        /// </summary>
        /// <param name="params">单个操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("reject")]
        public async Task<ApiResult> Reject([FromBody] CompetitionSingleParams @params)
        {
            return await _competitionService.RejectAsync(@params.Id, @params.ReviewComments, @params.ReviewerId);
        }


    }
} 