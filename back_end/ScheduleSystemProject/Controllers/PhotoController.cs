using Microsoft.AspNetCore.Mvc;
using Interface;
using Model.Dto.Photo;
using Model.Other;
using WebAPI.Controllers;
using SqlSugar;
using Model.Entitys;

namespace ScheduleSystemProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PhotoController : BaseController
    {
        private readonly IPhotoService _photoService;
        private readonly ISqlSugarClient _db;

        public PhotoController(IPhotoService photoService, ISqlSugarClient db)
        {
            _photoService = photoService;
            _db = db;
        }

        /// <summary>
        /// 获取头像列表
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="type">类型</param>
        /// <returns>头像列表</returns>
        [HttpGet("list")]
        public async Task<ApiResult> GetPhotoList(
            [FromQuery] string? id,
            [FromQuery] string? type)
        {
            var searchParams = new PhotoHandleSearchParams
            {
                Id = id,
                Type = type
            };

            return await _photoService.GetPhotoListAsync(searchParams);
        }

        /// <summary>
        /// 获取头像详情（包含图片数据）
        /// </summary>
        /// <param name="id">头像ID</param>
        /// <returns>头像详情</returns>
        [HttpGet("detail/{id}")]
        public async Task<ApiResult> GetPhotoDetail(string id)
        {
            return await _photoService.GetPhotoDetailAsync(id);
        }

        /// <summary>
        /// 上传/更新头像
        /// </summary>
        /// <param name="uploadParams">上传参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("upload")]
        public async Task<ApiResult> UploadPhoto([FromBody] PhotoUploadParams uploadParams)
        {
            return await _photoService.UploadPhotoAsync(uploadParams);
        }

        /// <summary>
        /// 批量删除头像
        /// </summary>
        /// <param name="deleteParams">删除参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("batchDelete")]
        public async Task<ApiResult> BatchDeletePhoto([FromBody] PhotoBatchDeleteParams deleteParams)
        {
            return await _photoService.BatchDeleteAsync(deleteParams.Ids);
        }

        /// <summary>
        /// 从更新申请更新头像到PHOTOS表（内部使用，不对外暴露）
        /// </summary>
        /// <param name="applicantId">申请人ID</param>
        /// <param name="applicantType">申请人类型</param>
        /// <param name="newPhotoBase64">新头像Base64数据</param>
        /// <returns>操作结果</returns>
        [HttpPost("updateFromApply")]
        public async Task<ApiResult> UpdatePhotoFromApply(
            [FromBody] dynamic requestBody)
        {
            try
            {
                string applicantId = requestBody.ApplicantId;
                string applicantType = requestBody.ApplicantType;
                string newPhotoBase64 = requestBody.NewPhotoBase64;
                
                return await _photoService.UpdatePhotoFromApplyAsync(applicantId, applicantType, newPhotoBase64);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"参数解析失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清空PHOTOS表中的头像数据（内部使用，不对外暴露）
        /// </summary>
        /// <param name="applicantId">申请人ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("clearPhoto")]
        public async Task<ApiResult> ClearPhoto([FromBody] dynamic requestBody)
        {
            try
            {
                string applicantId = requestBody.ApplicantId;
                return await _photoService.ClearPhotoAsync(applicantId);
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"参数解析失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 删除单个头像
        /// </summary>
        /// <param name="deleteParams">删除参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("delete")]
        public async Task<ApiResult> DeletePhoto([FromBody] PhotoSingleDeleteParams deleteParams)
        {
            return await _photoService.DeleteAsync(deleteParams.Id);
        }

        /// <summary>
        /// 测试方法 - 验证实体映射和数据查询
        /// </summary>
        [HttpGet("test")]
        public async Task<ApiResult> TestQuery()
        {
            try
            {
                Console.WriteLine("=== 开始全面测试头像数据 ===");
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
                    var tableExistsQuery = @"SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = 'PHOTOS'";
                    var tableExists = await _db.Ado.GetIntAsync(tableExistsQuery);
                    
                    var schemaTableQuery = @"SELECT COUNT(*) FROM ALL_TABLES WHERE OWNER = 'SCHEDULE' AND TABLE_NAME = 'PHOTOS'";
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
                    var countSql = "SELECT COUNT(*) FROM SCHEDULE.PHOTOS";
                    var totalCount = await _db.Ado.GetIntAsync(countSql);
                    testResults["DirectSqlCount"] = totalCount;
                    Console.WriteLine($"直接SQL查询总记录数: {totalCount}");
                }
                catch (Exception countEx)
                {
                    testResults["DirectSqlCount"] = $"FAILED: {countEx.Message}";
                    Console.WriteLine($"直接SQL计数失败: {countEx.Message}");
                }

                // 测试4: SqlSugar实体查询（不加载BLOB数据）
                try
                {
                    var entityQuery = _db.Queryable<Photos>().Select(p => new { p.Id, p.Type });
                    var generateSql = entityQuery.ToSqlString();
                    Console.WriteLine($"SqlSugar生成的SQL: {generateSql}");
                    
                    var photoEntities = await entityQuery.Take(3).ToListAsync();
                    var entityData = photoEntities.Select(p => new
                    {
                        Id = p.Id ?? "",
                        Type = p.Type ?? ""
                    }).ToList();
                    
                    testResults["EntityQuery"] = new
                    {
                        Count = photoEntities.Count,
                        GeneratedSql = generateSql,
                        Data = entityData
                    };
                    
                    Console.WriteLine($"SqlSugar实体查询结果数量: {photoEntities.Count}");
                }
                catch (Exception entityEx)
                {
                    testResults["EntityQuery"] = $"FAILED: {entityEx.Message}";
                    Console.WriteLine($"SqlSugar实体查询失败: {entityEx.Message}");
                }

                // 测试5: 测试类型约束
                try
                {
                    var typeSql = "SELECT DISTINCT TYPE FROM SCHEDULE.PHOTOS";
                    var types = await _db.Ado.SqlQueryAsync<string>(typeSql);
                    testResults["TypeConstraint"] = types;
                    Console.WriteLine($"数据库中的类型: {string.Join(", ", types)}");
                }
                catch (Exception typeEx)
                {
                    testResults["TypeConstraint"] = $"FAILED: {typeEx.Message}";
                    Console.WriteLine($"类型查询失败: {typeEx.Message}");
                }

                Console.WriteLine("=== 全面测试完成 ===");
                
                return ResultHelper.Success(new
                {
                    Message = "头像数据综合测试完成",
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
    }
}