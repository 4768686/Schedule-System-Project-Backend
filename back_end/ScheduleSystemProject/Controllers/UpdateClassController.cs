using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.UpdateClass;
using Model.Other;
using WebAPI.Controllers;
using SqlSugar;
using Model.Entitys;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UpdateClassController : BaseController
    {
        private readonly IUpdateClassService _updateClassService;
        private readonly ISqlSugarClient _db;

        public UpdateClassController(IUpdateClassService updateClassService, ISqlSugarClient db)
        {
            _updateClassService = updateClassService;
            _db = db;
        }

        /// <summary>
        /// 获取授课申请列表
        /// </summary>
        /// <param name="applyId">申请ID</param>
        /// <param name="teacherId">教师ID</param>
        /// <param name="courseId">课程ID</param>
        /// <param name="state">处理状态</param>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <returns>授课申请列表</returns>
        [HttpGet("list")]
        public async Task<ApiResult> GetUpdateClassList(
            [FromQuery] string? applyId,
            [FromQuery] string? teacherId,
            [FromQuery] string? courseId,
            [FromQuery] string? state,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var searchParams = new UpdateClassHandleSearchParams
            {
                ApplyId = applyId,
                TeacherId = teacherId,
                CourseId = courseId,
                State = state,
                StartDate = startDate,
                EndDate = endDate
            };

            return await _updateClassService.GetUpdateClassListAsync(searchParams);
        }

        /// <summary>
        /// 测试方法 - 验证实体映射和数据查询
        /// </summary>
        [HttpGet("test")]
        public async Task<ApiResult> TestQuery()
        {
            try
            {
                Console.WriteLine("=== 开始全面测试授课申请数据 ===");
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
                    var tableExistsQuery = @"SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = 'UPDATE_CLASS_APPLY_TTOA'";
                    var tableExists = await _db.Ado.GetIntAsync(tableExistsQuery);
                    
                    var schemaTableQuery = @"SELECT COUNT(*) FROM ALL_TABLES WHERE OWNER = 'SCHEDULE' AND TABLE_NAME = 'UPDATE_CLASS_APPLY_TTOA'";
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
                    var countSql = "SELECT COUNT(*) FROM SCHEDULE.UPDATE_CLASS_APPLY_TTOA";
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
                    var entityQuery = _db.Queryable<UpdateClassApply>();
                    var generateSql = entityQuery.ToSqlString();
                    Console.WriteLine($"SqlSugar生成的SQL: {generateSql}");
                    
                    var updateClassEntities = await entityQuery.Take(3).ToListAsync();
                    var entityData = updateClassEntities.Select(u => new
                    {
                        ApplyId = u.ApplyId ?? "",
                        TeacherId = u.TeacherId ?? "",
                        CourseId = u.CourseId ?? "",
                        State = u.State ?? "",
                        Information = u.Information ?? "",
                        ApplyTime = u.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss")
                    }).ToList();
                    
                    testResults["EntityQuery"] = new
                    {
                        Count = updateClassEntities.Count,
                        GeneratedSql = generateSql,
                        Data = entityData
                    };
                    
                    Console.WriteLine($"SqlSugar实体查询结果数量: {updateClassEntities.Count}");
                }
                catch (Exception entityEx)
                {
                    testResults["EntityQuery"] = $"FAILED: {entityEx.Message}";
                    Console.WriteLine($"SqlSugar实体查询失败: {entityEx.Message}");
                }

                // 测试5: 直接SQL查询样本数据
                try
                {
                    var sampleSql = @"SELECT APPLY_ID, TEACHER_ID, COURSE_ID, STATE, INFORMATION, APPLY_TIME 
                                    FROM SCHEDULE.UPDATE_CLASS_APPLY_TTOA 
                                    WHERE ROWNUM <= 3 
                                    ORDER BY APPLY_TIME DESC";
                    
                    var sampleData = await _db.Ado.GetDataTableAsync(sampleSql);
                    var sqlData = new List<object>();
                    
                    for (int i = 0; i < sampleData.Rows.Count; i++)
                    {
                        var row = sampleData.Rows[i];
                        sqlData.Add(new
                        {
                            ApplyId = row["APPLY_ID"]?.ToString() ?? "",
                            TeacherId = row["TEACHER_ID"]?.ToString() ?? "",
                            CourseId = row["COURSE_ID"]?.ToString() ?? "",
                            State = row["STATE"]?.ToString() ?? "",
                            Information = row["INFORMATION"]?.ToString() ?? "",
                            ApplyTime = row["APPLY_TIME"]?.ToString() ?? ""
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
        /// 批量同意授课申请
        /// </summary>
        /// <param name="params">批量操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchApprove")]
        public async Task<ApiResult> BatchApprove([FromBody] UpdateClassBatchParams @params)
        {
            return await _updateClassService.BatchApproveAsync(@params.Ids);
        }

        /// <summary>
        /// 批量拒绝授课申请
        /// </summary>
        /// <param name="params">批量操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchReject")]
        public async Task<ApiResult> BatchReject([FromBody] UpdateClassBatchParams @params)
        {
            return await _updateClassService.BatchRejectAsync(@params.Ids);
        }

        /// <summary>
        /// 同意单个授课申请
        /// </summary>
        /// <param name="params">单个操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("approve")]
        public async Task<ApiResult> Approve([FromBody] UpdateClassSingleParams @params)
        {
            return await _updateClassService.ApproveAsync(@params.Id, @params.ReviewComments, @params.ReviewerId);
        }

        /// <summary>
        /// 拒绝单个授课申请
        /// </summary>
        /// <param name="params">单个操作参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("reject")]
        public async Task<ApiResult> Reject([FromBody] UpdateClassSingleParams @params)
        {
            return await _updateClassService.RejectAsync(@params.Id, @params.ReviewComments, @params.ReviewerId);
        }
    }
}