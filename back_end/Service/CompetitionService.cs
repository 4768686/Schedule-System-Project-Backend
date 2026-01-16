using Interface;
using Model.Dto.Competition;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System.Linq;

namespace Service
{
    public class CompetitionService : ICompetitionService
    {
        private readonly ISqlSugarClient _db;

        public CompetitionService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取竞赛申请列表
        /// </summary>
        public async Task<ApiResult> GetCompetitionListAsync(CompetitionHandleSearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== 开始查询竞赛列表 ===");
                Console.WriteLine($"搜索参数: ContestId={searchParams.ContestId}, Name={searchParams.Name}, Grade={searchParams.Grade}, State={searchParams.State}");

                // 方法1: 先尝试直接SQL查询来验证表和数据是否存在
                try
                {
                    var testSql = "SELECT COUNT(*) FROM SCHEDULE.CONTEST";
                    var count = await _db.Ado.GetIntAsync(testSql);
                    Console.WriteLine($"直接SQL查询表记录总数: {count}");
                    
                    if (count > 0)
                    {
                        var sampleSql = "SELECT CONTEST_ID, NAME, GRADE, STATE FROM SCHEDULE.CONTEST WHERE ROWNUM <= 3";
                        var sampleData = await _db.Ado.GetDataTableAsync(sampleSql);
                        Console.WriteLine($"样本数据行数: {sampleData.Rows.Count}");
                        
                        for (int i = 0; i < sampleData.Rows.Count; i++)
                        {
                            var row = sampleData.Rows[i];
                            Console.WriteLine($"样本数据[{i}]: CONTEST_ID={row["CONTEST_ID"]}, NAME={row["NAME"]}, GRADE={row["GRADE"]}, STATE={row["STATE"]}");
                        }
                    }
                }
                catch (Exception sqlEx)
                {
                    Console.WriteLine($"直接SQL查询失败: {sqlEx.Message}");
                }

                // 方法2: 使用SqlSugar实体查询
                Console.WriteLine("开始使用SqlSugar实体查询...");
                var query = _db.Queryable<Contest>();
                
                // 打印生成的SQL
                var generateSql = query.ToSqlString();
                Console.WriteLine($"SqlSugar生成的SQL: {generateSql}");

                // 构建查询条件
                if (!string.IsNullOrEmpty(searchParams.ContestId))
                {
                    query = query.Where(c => c.ContestId == searchParams.ContestId);
                }

                if (!string.IsNullOrEmpty(searchParams.Name))
                {
                    query = query.Where(c => c.Name.Contains(searchParams.Name));
                }

                if (!string.IsNullOrEmpty(searchParams.Grade))
                {
                    query = query.Where(c => c.Grade == searchParams.Grade);
                }

                if (!string.IsNullOrEmpty(searchParams.State))
                {
                    query = query.Where(c => c.State == searchParams.State);
                }

                var finalSql = query.ToSqlString();
                Console.WriteLine($"最终查询SQL: {finalSql}");

                var contests = await query.OrderByDescending(c => c.CreateTime).ToListAsync();
                Console.WriteLine($"实体查询结果数量: {contests.Count}");

                if (contests.Count > 0)
                {
                    var first = contests[0];
                    Console.WriteLine($"第一条实体数据: ContestId='{first.ContestId}', Name='{first.Name}', Grade='{first.Grade}', State='{first.State}'");
                    Console.WriteLine($"第一条实体数据长度: ContestId={first.ContestId?.Length ?? 0}, Name={first.Name?.Length ?? 0}");
                }

                // 转换为 DTO
                var result = contests.Select(c => new CompetitionHandleItem
                {
                    contestId = c.ContestId ?? "",
                    name = c.Name ?? "",
                    contestTime = c.ContestTime,
                    grade = c.Grade ?? "",
                    url = c.Url ?? "",
                    information = c.Information ?? "",
                    numbers = c.Numbers,
                    createTime = c.CreateTime,
                    updateTime = c.UpdateTime,
                    state = c.State ?? "",
                    reviewTime = c.ReviewTime,
                    reviewComments = c.ReviewComments ?? ""
                }).ToList();

                Console.WriteLine($"DTO转换结果数量: {result.Count}");
                if (result.Count > 0)
                {
                    var firstDto = result[0];
                    Console.WriteLine($"第一条DTO数据: contestId='{firstDto.contestId}', name='{firstDto.name}', grade='{firstDto.grade}', state='{firstDto.state}'");
                }

                Console.WriteLine("=== 查询竞赛列表完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询竞赛列表异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取竞赛列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量同意竞赛申请
        /// </summary>
        public async Task<ApiResult> BatchApproveAsync(List<string> ids)
        {
            try
            {
                Console.WriteLine("=== 开始批量同意竞赛申请 ===");
                Console.WriteLine($"待同意的竞赛ID数量: {ids?.Count ?? 0}");
                Console.WriteLine($"竞赛ID列表: {string.Join(", ", ids ?? new List<string>())}");

                if (ids == null || ids.Count == 0)
                {
                    Console.WriteLine("错误: 没有选择要同意的竞赛");
                    return ResultHelper.Error("请选择要同意的竞赛");
                }

                // 先检查这些记录是否存在
                var existingRecords = await _db.Queryable<Contest>()
                    .Where(c => ids.Contains(c.ContestId))
                    .Select(c => new { c.ContestId, c.Name, c.State })
                    .ToListAsync();
                
                Console.WriteLine($"找到的现有记录数量: {existingRecords.Count}");
                foreach (var record in existingRecords)
                {
                    Console.WriteLine($"现有记录: ContestId={record.ContestId}, Name={record.Name}, State={record.State}");
                }

                var updateBuilder = _db.Updateable<Contest>()
                    .SetColumns(c => new Contest
                    {
                        State = "Y",
                        ReviewTime = DateTime.Now,
                        UpdateTime = DateTime.Now
                    })
                    .Where(c => ids.Contains(c.ContestId));

                // 打印生成的SQL
                var updateSql = updateBuilder.ToSql();
                Console.WriteLine($"生成的更新SQL: {updateSql}");

                var result = await updateBuilder.ExecuteCommandAsync();
                Console.WriteLine($"更新操作影响的行数: {result}");

                if (result > 0)
                {
                    Console.WriteLine("=== 批量同意操作成功 ===");
                    return ResultHelper.Success($"成功同意 {result} 个竞赛申请");
                }
                else
                {
                    Console.WriteLine("警告: 更新操作没有影响任何行");
                    return ResultHelper.Error("没有找到可更新的竞赛记录");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量同意操作异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"批量同意失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量拒绝竞赛申请
        /// </summary>
        public async Task<ApiResult> BatchRejectAsync(List<string> ids)
        {
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    return ResultHelper.Error("请选择要拒绝的竞赛");
                }

                var result = await _db.Updateable<Contest>()
                    .SetColumns(c => new Contest
                    {
                        State = "N",
                        ReviewTime = DateTime.Now,
                        UpdateTime = DateTime.Now
                    })
                    .Where(c => ids.Contains(c.ContestId))
                    .ExecuteCommandAsync();

                return ResultHelper.Success($"成功拒绝 {result} 个竞赛申请");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"批量拒绝失败: {ex.Message}");
            }
        }



        /// <summary>
        /// 同意单个竞赛申请
        /// </summary>
        public async Task<ApiResult> ApproveAsync(string id, string reviewComments, int reviewerId)
        {
            try
            {
                Console.WriteLine("=== 开始单个同意竞赛申请 ===");
                Console.WriteLine($"竞赛ID: {id}");
                Console.WriteLine($"审核意见: {reviewComments}");
                Console.WriteLine($"审核人ID: {reviewerId}");

                if (string.IsNullOrEmpty(id))
                {
                    Console.WriteLine("错误: 竞赛ID为空");
                    return ResultHelper.Error("竞赛ID不能为空");
                }

                // 先检查记录是否存在
                var existingRecord = await _db.Queryable<Contest>()
                    .Where(c => c.ContestId == id)
                    .Select(c => new { c.ContestId, c.Name, c.State })
                    .FirstAsync();

                if (existingRecord != null)
                {
                    Console.WriteLine($"找到现有记录: ContestId={existingRecord.ContestId}, Name={existingRecord.Name}, State={existingRecord.State}");
                }
                else
                {
                    Console.WriteLine("警告: 未找到对应的竞赛记录");
                }

                var updateBuilder = _db.Updateable<Contest>()
                    .SetColumns(c => new Contest
                    {
                        State = "Y",
                        ReviewTime = DateTime.Now,
                        ReviewComments = reviewComments,
                        UpdateTime = DateTime.Now
                    })
                    .Where(c => c.ContestId == id);

                var updateSql = updateBuilder.ToSql();
                Console.WriteLine($"生成的更新SQL: {updateSql}");

                var result = await updateBuilder.ExecuteCommandAsync();
                Console.WriteLine($"更新操作影响的行数: {result}");

                if (result > 0)
                {
                    Console.WriteLine("=== 单个同意操作成功 ===");
                    return ResultHelper.Success("同意成功");
                }
                else
                {
                    Console.WriteLine("警告: 更新操作没有影响任何行");
                    return ResultHelper.Error("竞赛不存在或已被处理");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"单个同意操作异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"同意失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 拒绝单个竞赛申请
        /// </summary>
        public async Task<ApiResult> RejectAsync(string id, string reviewComments, int reviewerId)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return ResultHelper.Error("竞赛ID不能为空");
                }

                var result = await _db.Updateable<Contest>()
                    .SetColumns(c => new Contest
                    {
                        State = "N",
                        ReviewTime = DateTime.Now,
                        ReviewComments = reviewComments,
                        UpdateTime = DateTime.Now
                    })
                    .Where(c => c.ContestId == id)
                    .ExecuteCommandAsync();

                if (result > 0)
                {
                    return ResultHelper.Success("拒绝成功");
                }
                else
                {
                    return ResultHelper.Error("竞赛不存在或已被处理");
                }
            }
            catch (Exception ex)
            {
                return ResultHelper.Error($"拒绝失败: {ex.Message}");
            }
        }


    }
} 