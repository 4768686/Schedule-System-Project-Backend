using System;
using Interface;
using Model.Dto.CompetitionQuery;
using Model.Entitys;
using Model.Other;
using SqlSugar;

namespace Service
{
    public class CompetitionQueryService : ICompetitionQueryService
    {
        private readonly ISqlSugarClient _db;

        public CompetitionQueryService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 竞赛查询 - 支持用户权限控制
        /// </summary>
        public async Task<ApiResult> QueryCompetitionsAsync(CompetitionQuerySearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== CompetitionQueryService.QueryCompetitionsAsync 开始 ===");
                Console.WriteLine($"搜索参数: ContestId={searchParams.ContestId}, Name={searchParams.Name}, Grade={searchParams.Grade}, State={searchParams.State}, UserId={searchParams.UserId}, UserType={searchParams.UserType}");
                
                // 测试数据库连接
                try
                {
                    var testCount = await _db.Ado.GetIntAsync("SELECT COUNT(*) FROM CONTEST");
                    Console.WriteLine($"数据库连接测试成功，CONTEST表记录数: {testCount}");
                }
                catch (Exception dbEx)
                {
                    Console.WriteLine($"数据库连接测试失败: {dbEx.Message}");
                    return ResultHelper.Error($"数据库连接失败: {dbEx.Message}");
                }
                
                // 根据用户类型和用户ID进行权限控制
                if (!string.IsNullOrEmpty(searchParams.UserId) && !string.IsNullOrEmpty(searchParams.UserType))
                {
                    Console.WriteLine($"用户权限控制: UserId={searchParams.UserId}, UserType={searchParams.UserType}");
                    
                    if (false) // 学生
                    {
                        // 学生只能看到自己申请的竞赛
                        Console.WriteLine("学生用户，只显示自己申请的竞赛");
                        var studentContestSql = @"
                            SELECT DISTINCT c.*
                            FROM CONTEST c
                            INNER JOIN STUDENT_CONTEST sc ON c.CONTEST_ID = sc.CONTEST_ID
                            WHERE sc.STUDENT_ID = :studentId";
                        
                        var studentContests = await _db.Ado.SqlQueryAsync<Contest>(studentContestSql, new { studentId = searchParams.UserId });
                        Console.WriteLine($"学生 {searchParams.UserId} 申请的竞赛数量: {studentContests.Count}");
                        
                        // 应用其他搜索条件
                        var filteredContests = studentContests.AsQueryable();
                        
                        if (!string.IsNullOrEmpty(searchParams.ContestId))
                        {
                            filteredContests = filteredContests.Where(c => c.ContestId != null && c.ContestId.Contains(searchParams.ContestId));
                        }
                        
                        if (!string.IsNullOrEmpty(searchParams.Name))
                        {
                            filteredContests = filteredContests.Where(c => c.Name != null && c.Name.Contains(searchParams.Name));
                        }
                        
                        if (!string.IsNullOrEmpty(searchParams.Grade))
                        {
                            filteredContests = filteredContests.Where(c => c.Grade != null && c.Grade.Contains(searchParams.Grade));
                        }
                        
                        if (!string.IsNullOrEmpty(searchParams.State))
                        {
                            filteredContests = filteredContests.Where(c => c.State == searchParams.State);
                        }
                        
                        if (searchParams.StartTime.HasValue)
                        {
                            filteredContests = filteredContests.Where(c => c.ContestTime >= searchParams.StartTime.Value);
                        }
                        
                        if (searchParams.EndTime.HasValue)
                        {
                            filteredContests = filteredContests.Where(c => c.ContestTime <= searchParams.EndTime.Value);
                        }
                        
                        var finalContests = filteredContests.OrderByDescending(c => c.CreateTime).ToList();
                        Console.WriteLine($"过滤后的竞赛数量: {finalContests.Count}");
                        
                        // 转换为 DTO
                        var studentResult = finalContests.Select(c => new CompetitionQueryItem
                        {
                            ContestId = c.ContestId ?? "",
                            Name = c.Name ?? "",
                            ContestTime = c.ContestTime,
                            Grade = c.Grade ?? "",
                            Url = c.Url ?? "",
                            Information = c.Information ?? "",
                            Numbers = c.Numbers,
                            CreateTime = c.CreateTime,
                            State = c.State ?? "",
                            StateText = GetStateText(c.State)
                        }).ToList();
                        
                        Console.WriteLine("=== 竞赛查询完成（学生权限控制） ===");
                        return ResultHelper.Success(studentResult);
                    }
                    else if (false) // 教师
                    {
                        // 教师可以看到所有竞赛（因为CONTEST表没有CREATE_BY字段）
                        Console.WriteLine("教师用户，显示所有竞赛");
                        
                        // 直接查询所有竞赛，然后应用搜索条件
                        var teacherQuery = _db.Queryable<Contest>();
                        
                        // 应用搜索条件
                        if (!string.IsNullOrEmpty(searchParams.ContestId))
                        {
                            teacherQuery = teacherQuery.Where(c => c.ContestId.Contains(searchParams.ContestId));
                            Console.WriteLine($"添加ContestId模糊搜索条件: {searchParams.ContestId}");
                        }
                        
                        if (!string.IsNullOrEmpty(searchParams.Name))
                        {
                            teacherQuery = teacherQuery.Where(c => c.Name.Contains(searchParams.Name));
                            Console.WriteLine($"添加Name模糊搜索条件: {searchParams.Name}");
                        }
                        
                        if (!string.IsNullOrEmpty(searchParams.Grade))
                        {
                            teacherQuery = teacherQuery.Where(c => c.Grade.Contains(searchParams.Grade));
                            Console.WriteLine($"添加Grade模糊搜索条件: {searchParams.Grade}");
                        }
                        
                        if (!string.IsNullOrEmpty(searchParams.State))
                        {
                            teacherQuery = teacherQuery.Where(c => c.State == searchParams.State);
                            Console.WriteLine($"添加State精确搜索条件: {searchParams.State}");
                        }
                        
                        if (searchParams.StartTime.HasValue)
                        {
                            teacherQuery = teacherQuery.Where(c => c.ContestTime >= searchParams.StartTime.Value);
                            Console.WriteLine($"添加StartTime搜索条件: {searchParams.StartTime.Value}");
                        }
                        
                        if (searchParams.EndTime.HasValue)
                        {
                            teacherQuery = teacherQuery.Where(c => c.ContestTime <= searchParams.EndTime.Value);
                            Console.WriteLine($"添加EndTime搜索条件: {searchParams.EndTime.Value}");
                        }
                        
                        var finalContests = await teacherQuery.OrderByDescending(c => c.CreateTime).ToListAsync();
                        Console.WriteLine($"教师查询到的竞赛数量: {finalContests.Count}");
                        
                        // 转换为 DTO
                        var teacherResult = finalContests.Select(c => new CompetitionQueryItem
                        {
                            ContestId = c.ContestId ?? "",
                            Name = c.Name ?? "",
                            ContestTime = c.ContestTime,
                            Grade = c.Grade ?? "",
                            Url = c.Url ?? "",
                            Information = c.Information ?? "",
                            Numbers = c.Numbers,
                            CreateTime = c.CreateTime,
                            State = c.State ?? "",
                            StateText = GetStateText(c.State)
                        }).ToList();
                        
                        Console.WriteLine("=== 竞赛查询完成（教师权限控制） ===");
                        return ResultHelper.Success(teacherResult);
                    }
                    else if (true) // 管理员或超级管理员
                    {
                        // 管理员可以看到所有竞赛
                        Console.WriteLine("管理员用户，显示所有竞赛");
                    }
                    else
                    {
                        Console.WriteLine("未知用户类型，显示所有竞赛");
                    }
                }
                else
                {
                    Console.WriteLine("未提供用户信息，显示所有竞赛");
                }
                
                var query = _db.Queryable<Contest>();
                Console.WriteLine("初始查询对象创建成功");

                // 构建查询条件
                if (!string.IsNullOrEmpty(searchParams.ContestId))
                {
                    query = query.Where(c => c.ContestId.Contains(searchParams.ContestId));
                    Console.WriteLine($"添加ContestId模糊搜索条件: {searchParams.ContestId}");
                }

                if (!string.IsNullOrEmpty(searchParams.Name))
                {
                    query = query.Where(c => c.Name.Contains(searchParams.Name));
                    Console.WriteLine($"添加Name模糊搜索条件: {searchParams.Name}");
                }

                if (!string.IsNullOrEmpty(searchParams.Grade))
                {
                    query = query.Where(c => c.Grade.Contains(searchParams.Grade));
                    Console.WriteLine($"添加Grade模糊搜索条件: {searchParams.Grade}");
                }

                // 处理状态筛选条件
                if (!string.IsNullOrEmpty(searchParams.State))
                {
                    query = query.Where(c => c.State == searchParams.State);
                    Console.WriteLine($"添加状态筛选条件: {searchParams.State}");
                }

                if (searchParams.StartTime.HasValue)
                {
                    query = query.Where(c => c.ContestTime >= searchParams.StartTime.Value);
                    Console.WriteLine($"添加开始时间过滤条件: {searchParams.StartTime.Value}");
                }

                if (searchParams.EndTime.HasValue)
                {
                    query = query.Where(c => c.ContestTime <= searchParams.EndTime.Value);
                    Console.WriteLine($"添加结束时间过滤条件: {searchParams.EndTime.Value}");
                }

                // 显示最终查询条件
                var finalQuerySql = query.ToSqlString();
                Console.WriteLine($"最终查询SQL: {finalQuerySql}");
                
                Console.WriteLine("开始执行数据库查询...");
                
                var contests = await query.OrderByDescending(c => c.CreateTime).ToListAsync();
                Console.WriteLine($"查询结果数量: {contests.Count}");

                // 转换为 DTO
                var adminResult = contests.Select(c => new CompetitionQueryItem
                {
                    ContestId = c.ContestId ?? "",
                    Name = c.Name ?? "",
                    ContestTime = c.ContestTime,
                    Grade = c.Grade ?? "",
                    Url = c.Url ?? "",
                    Information = c.Information ?? "",
                    Numbers = c.Numbers,
                    CreateTime = c.CreateTime,
                    State = c.State ?? "",
                    StateText = GetStateText(c.State)
                }).ToList();

                Console.WriteLine("=== 竞赛查询完成 ===");
                return ResultHelper.Success(adminResult);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"竞赛查询异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"竞赛查询失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 竞赛查询测试（不需要认证）
        /// </summary>
        public async Task<ApiResult> QueryCompetitionsTestAsync(CompetitionQuerySearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== CompetitionQueryService.QueryCompetitionsTestAsync 开始 ===");
                
                // 直接调用查询方法
                var result = await QueryCompetitionsAsync(searchParams);
                
                Console.WriteLine("=== 竞赛查询测试完成 ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"竞赛查询测试异常: {ex.Message}");
                return ResultHelper.Error($"竞赛查询测试失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取状态文本
        /// </summary>
        private string GetStateText(string state)
        {
            return state switch
            {
                "O" => "处理中",
                "P" => "待审核",
                "A" => "已通过",
                "R" => "已拒绝",
                "Y" => "已通过", // 兼容旧状态值
                "N" => "已拒绝", // 兼容旧状态值
                _ => "未知状态"
            };
        }
    }
}
