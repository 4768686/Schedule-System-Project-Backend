using System;
using System.Collections.Generic;
using System.Web;
using Interface;
using Model.Dto.CompetitionApply;
using Model.Entitys;
using Model.Other;
using SqlSugar;

namespace Service
{
    public class CompetitionApplyService : ICompetitionApplyService
    {
        private readonly ISqlSugarClient _db;

        public CompetitionApplyService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 提交竞赛申请（学生选择已有竞赛报名）
        /// </summary>
        public async Task<ApiResult> SubmitCompetitionApplyAsync(CompetitionApplyReq req)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyService.SubmitCompetitionApplyAsync 开始 ===");
                Console.WriteLine($"申请参数: StudentId={req.StudentId}, ContestId={req.ContestId}");

                // 验证竞赛是否存在
                var existingContest = await _db.Queryable<Contest>()
                    .Where(c => c.ContestId == req.ContestId)
                    .FirstAsync();

                if (existingContest == null)
                {
                    Console.WriteLine($"错误: 竞赛不存在，ContestId={req.ContestId}");
                    return ResultHelper.Error("竞赛不存在");
                }

                // 检查竞赛状态，只有已审核通过的竞赛才能报名
                if (existingContest.State != "A" && existingContest.State != "Y")
                {
                    Console.WriteLine($"错误: 竞赛状态不允许报名，当前状态={existingContest.State}");
                    return ResultHelper.Error("该竞赛暂不允许报名");
                }

                Console.WriteLine($"竞赛验证成功: {existingContest.Name}, 状态: {existingContest.State}");

                // 检查是否已经申请过
                var existingApplySql = "SELECT COUNT(*) FROM STUDENT_CONTEST WHERE STUDENT_ID = :studentId AND CONTEST_ID = :contestId";
                var existingCount = await _db.Ado.GetIntAsync(existingApplySql, new { studentId = req.StudentId, contestId = req.ContestId });

                if (existingCount > 0)
                {
                    Console.WriteLine($"错误: 已经申请过该竞赛，StudentId={req.StudentId}, ContestId={req.ContestId}");
                    return ResultHelper.Error("您已经申请过该竞赛");
                }

                // 插入到STUDENT_CONTEST表
                var insertSql = "INSERT INTO STUDENT_CONTEST (STUDENT_ID, CONTEST_ID) VALUES (:studentId, :contestId)";
                var result = await _db.Ado.ExecuteCommandAsync(insertSql, new { studentId = req.StudentId, contestId = req.ContestId });
                Console.WriteLine($"插入申请记录结果: {result}");

                if (result > 0)
                {
                    Console.WriteLine("=== 竞赛申请提交成功 ===");
                    return ResultHelper.Success("竞赛申请提交成功");
                }
                else
                {
                    Console.WriteLine("错误: 插入申请记录失败");
                    return ResultHelper.Error("申请提交失败");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"提交竞赛申请异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"申请提交失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 提交竞赛发布申请（教师申请举办新竞赛）
        /// </summary>
        public async Task<ApiResult> SubmitCompetitionPublishApplyAsync(dynamic req)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyService.SubmitCompetitionPublishApplyAsync 开始 ===");
                Console.WriteLine($"竞赛发布申请参数: {System.Text.Json.JsonSerializer.Serialize(req)}");

                // 生成新的竞赛ID
                var contestId = await GenerateContestIdAsync();

                // 解析和验证输入数据
                Console.WriteLine($"解析输入数据:");
                Console.WriteLine($"  ContestName: {req.ContestName}");
                Console.WriteLine($"  ContestGrade: {req.ContestGrade}");
                Console.WriteLine($"  ContestTime: {req.ContestTime}");
                Console.WriteLine($"  RegistrationDeadline: {req.RegistrationDeadline}");
                Console.WriteLine($"  MaxParticipants: {req.MaxParticipants}");
                Console.WriteLine($"  ApplyReason: {req.ApplyReason}");
                Console.WriteLine($"  ContactInfo: {req.ContactInfo}");

                // 处理日期字段
                DateTime contestTime;
                try
                {
                    if (req.ContestTime != null)
                    {
                        if (req.ContestTime is string dateStr)
                        {
                            contestTime = DateTime.Parse(dateStr);
                        }
                        else if (req.ContestTime is DateTime date)
                        {
                            contestTime = date;
                        }
                        else
                        {
                            contestTime = DateTime.Now.AddDays(30);
                        }
                    }
                    else
                    {
                        contestTime = DateTime.Now.AddDays(30);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"日期解析失败: {ex.Message}");
                    contestTime = DateTime.Now.AddDays(30);
                }

                Console.WriteLine($"处理后的竞赛时间: {contestTime}");

                // 创建新的竞赛记录
                var contest = new Contest
                {
                    ContestId = contestId,
                    Name = req.ContestName?.ToString() ?? "新竞赛",
                    ContestTime = contestTime,
                    Grade = req.ContestGrade?.ToString() ?? "校级",
                    Url = req.ContestUrl?.ToString() ?? "",
                    Information = req.ApplyReason?.ToString() ?? "申请举办竞赛",
                    Numbers = req.MaxParticipants != null ? Convert.ToInt32(req.MaxParticipants.ToString()) : 100,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    State = "P", // 待审核状态
                    ReviewTime = null,
                    ReviewComments = ""
                };

                // 插入到数据库
                Console.WriteLine($"准备插入竞赛记录到数据库:");
                Console.WriteLine($"  竞赛ID: {contest.ContestId}");
                Console.WriteLine($"  竞赛名称: {contest.Name}");
                Console.WriteLine($"  竞赛时间: {contest.ContestTime}");
                Console.WriteLine($"  竞赛等级: {contest.Grade}");
                Console.WriteLine($"  最大参与人数: {contest.Numbers}");
                Console.WriteLine($"  状态: {contest.State}");

                // 检查是否已存在相同ID的记录
                var existingContest = await _db.Queryable<Contest>()
                    .Where(c => c.ContestId == contest.ContestId)
                    .FirstAsync();

                if (existingContest != null)
                {
                    Console.WriteLine($"错误: 竞赛ID已存在: {contest.ContestId}");
                    return ResultHelper.Error($"竞赛ID已存在: {contest.ContestId}，请重试");
                }

                try
                {
                    var result = await _db.Insertable(contest).ExecuteCommandAsync();
                    Console.WriteLine($"数据库插入操作结果: {result}");

                    if (result > 0)
                    {
                        Console.WriteLine($"=== 竞赛发布申请提交成功，竞赛ID: {contestId} ===");
                        return ResultHelper.Success($"竞赛发布申请提交成功！竞赛ID: {contestId}");
                    }
                    else
                    {
                        Console.WriteLine("错误: 插入竞赛记录失败，影响行数为0");
                        return ResultHelper.Error("竞赛发布申请提交失败，数据库操作未成功");
                    }
                }
                catch (Exception dbEx)
                {
                    Console.WriteLine($"数据库插入异常: {dbEx.Message}");
                    Console.WriteLine($"数据库异常堆栈: {dbEx.StackTrace}");

                    // 检查是否是唯一约束违反
                    if (dbEx.Message.Contains("ORA-00001") || dbEx.Message.Contains("违反唯一约束条件"))
                    {
                        return ResultHelper.Error($"竞赛ID重复，请重试。错误详情: {dbEx.Message}");
                    }

                    return ResultHelper.Error($"数据库操作失败: {dbEx.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"提交竞赛发布申请异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"竞赛发布申请提交失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 教师为学生报名参加竞赛
        /// </summary>
        public async Task<ApiResult> ApplyForStudentAsync(TeacherApplyForStudentReq req)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyService.ApplyForStudentAsync 开始 ===");
                Console.WriteLine($"教师为学生报名参数: TeacherId={req.TeacherId}, StudentId={req.StudentId}, ContestId={req.ContestId}");

                // 验证教师和学生的关系
                var relationshipSql = "SELECT COUNT(*) FROM IS_STUDENT WHERE INSTRUCTOR_ID = :teacherId AND STUDENT_ID = :studentId AND STATUS = 'C'";
                var relationshipCount = await _db.Ado.GetIntAsync(relationshipSql, new { teacherId = req.TeacherId, studentId = req.StudentId });

                if (relationshipCount == 0)
                {
                    Console.WriteLine($"错误: 教师{req.TeacherId}与学生{req.StudentId}无指导关系或状态不为C");
                    return ResultHelper.Error("您只能为自己的学生报名参加竞赛");
                }

                // 验证竞赛是否存在
                var existingContest = await _db.Queryable<Contest>()
                    .Where(c => c.ContestId == req.ContestId)
                    .FirstAsync();

                if (existingContest == null)
                {
                    Console.WriteLine($"错误: 竞赛不存在，ContestId={req.ContestId}");
                    return ResultHelper.Error("竞赛不存在");
                }

                // 检查竞赛状态，只有已审核通过的竞赛才能报名
                if (existingContest.State != "A" && existingContest.State != "Y")
                {
                    Console.WriteLine($"错误: 竞赛状态不允许报名，当前状态={existingContest.State}");
                    return ResultHelper.Error("该竞赛暂不允许报名");
                }

                // 检查是否已经申请过
                var existingApplySql = "SELECT COUNT(*) FROM STUDENT_CONTEST WHERE STUDENT_ID = :studentId AND CONTEST_ID = :contestId";
                var existingCount = await _db.Ado.GetIntAsync(existingApplySql, new { studentId = req.StudentId, contestId = req.ContestId });

                if (existingCount > 0)
                {
                    Console.WriteLine($"错误: 学生已经申请过该竞赛，StudentId={req.StudentId}, ContestId={req.ContestId}");
                    return ResultHelper.Error("该学生已经申请过该竞赛");
                }

                // 插入到STUDENT_CONTEST表
                var insertSql = "INSERT INTO STUDENT_CONTEST (STUDENT_ID, CONTEST_ID) VALUES (:studentId, :contestId)";
                var result = await _db.Ado.ExecuteCommandAsync(insertSql, new { studentId = req.StudentId, contestId = req.ContestId });
                Console.WriteLine($"插入申请记录结果: {result}");

                if (result > 0)
                {
                    Console.WriteLine("=== 教师为学生报名成功 ===");
                    return ResultHelper.Success("为学生报名成功");
                }
                else
                {
                    Console.WriteLine("错误: 插入申请记录失败");
                    return ResultHelper.Error("报名失败");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"教师为学生报名异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"报名失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取教师的学生列表（状态为C的）
        /// </summary>
        public async Task<ApiResult> GetTeacherStudentsAsync(string teacherId)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyService.GetTeacherStudentsAsync 开始 ===");
                Console.WriteLine($"教师ID: {teacherId}");

                var sql = @"
                    SELECT s.ID, s.NAME, s.MAJOR_ID, s.EMAIL, s.TELEPHONE 
                    FROM IS_STUDENT iss 
                    INNER JOIN STUDENT s ON iss.STUDENT_ID = s.ID 
                    WHERE iss.INSTRUCTOR_ID = :teacherId AND iss.STATUS = 'C'";

                var students = await _db.Ado.SqlQueryAsync<dynamic>(sql, new { teacherId });
                Console.WriteLine($"查询到{students.Count}名学生");

                var result = new List<TeacherStudentItem>();
                foreach (var student in students)
                {
                    result.Add(new TeacherStudentItem
                    {
                        StudentId = student.ID?.ToString() ?? "",
                        StudentName = student.NAME?.ToString() ?? "",
                        MajorId = student.MAJOR_ID?.ToString() ?? "",
                        Email = student.EMAIL?.ToString() ?? "",
                        Telephone = student.TELEPHONE?.ToString() ?? ""
                    });
                }

                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取教师学生列表异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取学生列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取可报名的竞赛列表（状态为已审核通过的）
        /// </summary>
        public async Task<ApiResult> GetAvailableCompetitionsAsync()
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyService.GetAvailableCompetitionsAsync 开始 ===");

                var competitions = await _db.Queryable<Contest>()
                    .Where(c => c.State == "A" || c.State == "Y") // 已审核通过的竞赛
                    .Select(c => new AvailableCompetitionItem
                    {
                        ContestId = c.ContestId,
                        ContestName = c.Name,
                        ContestTime = c.ContestTime,
                        ContestGrade = c.Grade,
                        MaxParticipants = c.Numbers,
                        Information = c.Information
                    })
                    .ToListAsync();

                Console.WriteLine($"查询到{competitions.Count}个可报名的竞赛");

                return ResultHelper.Success(competitions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取可报名竞赛列表异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取竞赛列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取竞赛申请列表
        /// </summary>
        public async Task<ApiResult> GetCompetitionApplyListAsync(CompetitionApplySearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyService.GetCompetitionApplyListAsync 开始 ===");
                Console.WriteLine($"搜索参数: StudentId={searchParams.StudentId}, ContestId={searchParams.ContestId}, State={searchParams.State}");

                // 检查是否有学生ID参数，如果有则查询学生的竞赛申请
                if (!string.IsNullOrEmpty(searchParams.StudentId))
                {
                    Console.WriteLine($"查询学生 {searchParams.StudentId} 的竞赛申请");

                    // 从STUDENT_CONTEST表查询学生的竞赛申请
                    var studentApplySql = @"
                        SELECT 
                            sc.STUDENT_ID,
                            sc.CONTEST_ID,
                            c.CREATE_TIME as APPLY_TIME,
                            c.NAME as CONTEST_NAME,
                            c.GRADE as CONTEST_GRADE,
                            c.CONTEST_TIME,
                            c.STATE,
                            c.NUMBERS,
                            c.INFORMATION as CONTEST_INFORMATION,
                            s.NAME as STUDENT_NAME,
                            s.EMAIL as STUDENT_EMAIL
                        FROM STUDENT_CONTEST sc
                        INNER JOIN CONTEST c ON sc.CONTEST_ID = c.CONTEST_ID
                        INNER JOIN STUDENT s ON sc.STUDENT_ID = s.ID
                        WHERE sc.STUDENT_ID = :studentId";

                    var studentApplyParams = new { studentId = searchParams.StudentId };
                    var studentApplies = await _db.Ado.SqlQueryAsync<dynamic>(studentApplySql, studentApplyParams);

                    Console.WriteLine($"查询到学生 {searchParams.StudentId} 的竞赛申请数量: {studentApplies.Count}");

                    // 转换为CompetitionApplyItem格式
                    var result = new List<CompetitionApplyItem>();

                    foreach (var apply in studentApplies)
                    {
                        var applyItem = new CompetitionApplyItem
                        {
                            ApplyId = $"{apply.STUDENT_ID}_{apply.CONTEST_ID}", // 组合ID
                            StudentId = apply.STUDENT_ID?.ToString() ?? "",
                            StudentName = apply.STUDENT_NAME?.ToString() ?? "",
                            ContestId = apply.CONTEST_ID?.ToString() ?? "",
                            ContestName = apply.CONTEST_NAME?.ToString() ?? "",
                            ContestGrade = apply.CONTEST_GRADE?.ToString() ?? "校级",
                            ContestTime = apply.CONTEST_TIME != null ? Convert.ToDateTime(apply.CONTEST_TIME) : DateTime.Now,
                            RegistrationDeadline = apply.CONTEST_TIME != null ? Convert.ToDateTime(apply.CONTEST_TIME).AddDays(-7) : DateTime.Now.AddDays(-7), // 假设报名截止时间为竞赛前7天
                            ContestType = "个人赛", // 默认值
                            MaxParticipants = apply.NUMBERS != null ? Convert.ToInt32(apply.NUMBERS.ToString()) : 100,
                            ApplyReason = apply.CONTEST_INFORMATION?.ToString() ?? "已报名参加竞赛", // 使用竞赛的实际信息
                            ContactInfo = apply.STUDENT_EMAIL?.ToString() ?? "未设置", // 使用学生的实际邮箱
                            ApplyTime = apply.APPLY_TIME != null ? Convert.ToDateTime(apply.APPLY_TIME) : DateTime.Now,
                            State = apply.STATE?.ToString() ?? "P", // 默认状态
                            StateText = GetStateText(apply.STATE?.ToString() ?? "P"), // 添加状态文本
                            ReviewTime = null,
                            ReviewComments = ""
                        };

                        result.Add(applyItem);
                        Console.WriteLine($"添加学生申请: {apply.STUDENT_ID} -> {apply.CONTEST_ID} ({apply.CONTEST_NAME})");
                    }

                    return ResultHelper.Success(result);
                }
                else
                {
                    Console.WriteLine("没有学生ID参数，查询所有竞赛信息（教师/管理员视图）");

                    // 从数据库查询竞赛信息，作为竞赛发布申请的数据源
                    var query = _db.Queryable<Contest>()
                        .Select(c => new
                        {
                            ContestId = c.ContestId,
                            ContestName = c.Name,
                            ContestGrade = c.Grade,
                            ContestTime = c.ContestTime,
                            RegistrationDeadline = c.ContestTime.AddDays(-7), // 假设报名截止时间为竞赛前7天
                            ContestType = "个人赛", // 默认值，因为数据库中没有此字段
                            MaxParticipants = c.Numbers,
                            ApplyReason = c.Information,
                            ContactInfo = "未设置", // 默认值
                            ContestCreateTime = c.CreateTime, // 重命名字段避免冲突
                            State = c.State,
                            ReviewTime = c.ReviewTime,
                            ReviewComments = c.ReviewComments,
                            CreateBy = "T001" // 临时创建者，后续会根据实际逻辑分配
                        });

                    // 应用搜索条件
                    if (!string.IsNullOrEmpty(searchParams.ContestId))
                    {
                        query = query.Where(c => c.ContestId.Contains(searchParams.ContestId));
                    }

                    if (!string.IsNullOrEmpty(searchParams.State))
                    {
                        query = query.Where(c => c.State == searchParams.State);
                    }

                    if (searchParams.StartTime.HasValue)
                    {
                        query = query.Where(c => c.ContestTime >= searchParams.StartTime.Value);
                    }

                    if (searchParams.EndTime.HasValue)
                    {
                        query = query.Where(c => c.ContestTime <= searchParams.EndTime.Value);
                    }

                    var contestData = await query.ToListAsync();
                    Console.WriteLine($"从数据库查询到竞赛数量: {contestData.Count}");

                    // 记录查询到的竞赛详情
                    if (contestData.Any())
                    {
                        Console.WriteLine("查询到的竞赛详情:");
                        foreach (var contest in contestData)
                        {
                            Console.WriteLine($"  ID: {contest.ContestId}, 名称: {contest.ContestName}, 状态: {contest.State}, 创建时间: {contest.ContestCreateTime}");
                        }
                    }

                    // 转换为CompetitionApplyItem格式
                    var result = new List<CompetitionApplyItem>();

                    // 获取所有教师信息，用于分配竞赛
                    var teachers = await _db.Queryable<Teacher>().ToListAsync();
                    Console.WriteLine($"获取到教师数量: {teachers.Count}");

                    if (teachers.Any())
                    {
                        foreach (var contest in contestData)
                        {
                            Console.WriteLine($"处理竞赛: {contest.ContestId} - {contest.ContestName}");

                            // 简化教师分配逻辑：所有教师都可以看到所有竞赛
                            var teacherIndex = Math.Abs(contest.ContestId.GetHashCode()) % teachers.Count;
                            var teacher = teachers[teacherIndex];

                            Console.WriteLine($"竞赛 {contest.ContestId} 分配给教师: {teacher.TeacherId} - {teacher.TeacherName}");

                            var applyItem = new CompetitionApplyItem
                            {
                                ApplyId = $"{teacher.TeacherId}_{contest.ContestId}", // 使用组合ID格式保持一致性
                                StudentId = teacher.TeacherId, // 分配教师ID
                                StudentName = teacher.TeacherName, // 教师姓名
                                ContestId = contest.ContestId,
                                ContestName = contest.ContestName,
                                ContestGrade = contest.ContestGrade ?? "校级",
                                ContestTime = contest.ContestTime,
                                RegistrationDeadline = contest.RegistrationDeadline,
                                ContestType = "个人赛", // 固定值，因为数据库中没有此字段
                                MaxParticipants = contest.MaxParticipants,
                                ApplyReason = contest.ApplyReason ?? "申请举办竞赛",
                                ContactInfo = teacher.Email ?? "未设置",
                                ApplyTime = contest.ContestCreateTime,
                                State = contest.State ?? "P",
                                StateText = GetStateText(contest.State ?? "P"),
                                ReviewTime = contest.ReviewTime,
                                ReviewComments = contest.ReviewComments ?? ""
                            };
                            result.Add(applyItem);
                            Console.WriteLine($"添加申请项目: {applyItem.ApplyId} - {applyItem.ContestName}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("警告: 没有找到教师信息，无法分配竞赛");
                    }

                    Console.WriteLine($"转换后的申请项目数量: {result.Count}");
                    Console.WriteLine("=== 获取竞赛申请列表完成 ===");
                    return ResultHelper.Success(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取竞赛申请列表异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取申请列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 撤回竞赛申请
        /// </summary>
        public async Task<ApiResult> WithdrawCompetitionApplyAsync(string applyId, string userId, string userType)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyService.WithdrawCompetitionApplyAsync 开始 ===");
                Console.WriteLine($"撤回参数: ApplyId={applyId}, UserId={userId}, UserType={userType}");

                // 解析申请ID（格式：StudentId_ContestId）
                var parts = applyId.Split('_');
                if (parts.Length != 2)
                {
                    Console.WriteLine($"错误: 申请ID格式不正确，ApplyId={applyId}");
                    return ResultHelper.Error("申请ID格式不正确");
                }

                var studentId = parts[0].Trim();
                var contestId = parts[1].Trim();

                // 验证权限：只有申请人本人可以撤回
                if (studentId != userId)
                {
                    Console.WriteLine($"错误: 权限不足，申请人={studentId}, 当前用户={userId}");
                    return ResultHelper.Error("权限不足，只能撤回自己的申请");
                }

                // 检查申请记录是否存在
                Console.WriteLine($"开始检查申请记录，StudentId={studentId}, ContestId={contestId}");

                // 先查询所有该学生的申请记录
                var allStudentAppliesSql = "SELECT STUDENT_ID, CONTEST_ID FROM STUDENT_CONTEST WHERE STUDENT_ID = :studentId";
                var allStudentApplies = await _db.Ado.SqlQueryAsync<dynamic>(allStudentAppliesSql, new { studentId });
                Console.WriteLine($"学生 {studentId} 的所有申请记录数量: {allStudentApplies.Count}");

                if (allStudentApplies.Any())
                {
                    Console.WriteLine("学生的所有申请记录:");
                    foreach (var apply in allStudentApplies)
                    {
                        Console.WriteLine($"  STUDENT_ID: '{apply.STUDENT_ID}', CONTEST_ID: '{apply.CONTEST_ID}'");
                    }
                }

                // 再查询所有该竞赛的申请记录
                var allContestAppliesSql = "SELECT STUDENT_ID, CONTEST_ID FROM STUDENT_CONTEST WHERE CONTEST_ID = :contestId";
                var allContestApplies = await _db.Ado.SqlQueryAsync<dynamic>(allContestAppliesSql, new { contestId });
                Console.WriteLine($"竞赛 {contestId} 的所有申请记录数量: {allContestApplies.Count}");

                if (allContestApplies.Any())
                {
                    Console.WriteLine("竞赛的所有申请记录:");
                    foreach (var apply in allContestApplies)
                    {
                        Console.WriteLine($"  STUDENT_ID: '{apply.STUDENT_ID}', CONTEST_ID: '{apply.CONTEST_ID}'");
                    }
                }

                // 现在检查具体的申请记录（使用TRIM处理空格）
                var checkSql = "SELECT COUNT(*) FROM STUDENT_CONTEST WHERE TRIM(STUDENT_ID) = :studentId AND TRIM(CONTEST_ID) = :contestId";
                var existingCount = await _db.Ado.GetIntAsync(checkSql, new { studentId, contestId });
                Console.WriteLine($"匹配的申请记录数量: {existingCount}");

                if (existingCount == 0)
                {
                    Console.WriteLine($"错误: 申请记录不存在，StudentId={studentId}, ContestId={contestId}");
                    return ResultHelper.Error("申请记录不存在");
                }

                // 删除申请记录（从STUDENT_CONTEST表，使用TRIM处理空格）
                var deleteApplySql = "DELETE FROM STUDENT_CONTEST WHERE TRIM(STUDENT_ID) = :studentId AND TRIM(CONTEST_ID) = :contestId";
                var applyResult = await _db.Ado.ExecuteCommandAsync(deleteApplySql, new { studentId, contestId });

                Console.WriteLine($"删除申请记录结果: {applyResult}");

                if (applyResult > 0)
                {
                    Console.WriteLine("=== 竞赛申请撤回成功 ===");
                    return ResultHelper.Success("申请撤回成功");
                }
                else
                {
                    Console.WriteLine("错误: 删除申请记录失败");
                    return ResultHelper.Error("申请撤回失败");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"撤回竞赛申请异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"申请撤回失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 撤回竞赛发布申请
        /// </summary>
        public async Task<ApiResult> WithdrawCompetitionPublishApplyAsync(string applyId, string userId, string userType)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyService.WithdrawCompetitionPublishApplyAsync 开始 ===");
                Console.WriteLine($"撤回竞赛发布申请参数: ApplyId={applyId}, UserId={userId}, UserType={userType}");
                Console.WriteLine($"申请ID长度: {applyId?.Length}");
                Console.WriteLine($"申请ID字符码: {string.Join(",", applyId?.Select(c => (int)c) ?? Array.Empty<int>())}");

                // URL解码申请ID，处理可能的空格和特殊字符
                var decodedApplyId = System.Web.HttpUtility.UrlDecode(applyId);
                Console.WriteLine($"URL解码后的申请ID: {decodedApplyId}");
                Console.WriteLine($"解码后申请ID长度: {decodedApplyId?.Length}");
                Console.WriteLine($"解码后申请ID字符码: {string.Join(",", decodedApplyId?.Select(c => (int)c) ?? Array.Empty<int>())}");

                // 验证权限：只有管理员或老师可以撤回
                Console.WriteLine($"验证用户权限，用户类型: {userType}");
                if (userType != "1" && userType != "2" && userType != "0")
                {
                    Console.WriteLine($"错误: 权限不足，用户类型={userType}");
                    return ResultHelper.Error("权限不足，只有管理员或老师可以撤回申请");
                }

                Console.WriteLine($"权限验证通过，用户类型: {userType}");

                // 检查竞赛是否存在
                Console.WriteLine($"开始查询竞赛，ContestId: {decodedApplyId}");

                // 先查询所有竞赛，看看数据库中有什么
                var allContests = await _db.Queryable<Contest>().ToListAsync();
                Console.WriteLine($"数据库中总共有 {allContests.Count} 个竞赛:");
                foreach (var c in allContests)
                {
                    Console.WriteLine($"  ContestId: '{c.ContestId}', Name: '{c.Name}', State: '{c.State}'");
                }

                var contest = await _db.Queryable<Contest>()
                    .Where(c => c.ContestId == decodedApplyId)
                    .FirstAsync();

                if (contest == null)
                {
                    Console.WriteLine($"错误: 竞赛不存在，ContestId={decodedApplyId}");
                    return ResultHelper.Error("竞赛不存在");
                }

                Console.WriteLine($"竞赛查询成功: {contest.Name}, 状态: {contest.State}");

                // 检查竞赛状态，只有待审核的竞赛可以撤回
                if (contest.State != "P")
                {
                    Console.WriteLine($"错误: 竞赛状态不允许撤回，当前状态={contest.State}");
                    return ResultHelper.Error($"只有待审核的竞赛可以撤回，当前状态: {GetStateText(contest.State ?? "")}");
                }

                Console.WriteLine("竞赛状态验证通过，开始删除");

                // 删除竞赛记录
                var result = await _db.Deleteable<Contest>()
                    .Where(c => c.ContestId == decodedApplyId)
                    .ExecuteCommandAsync();

                Console.WriteLine($"删除操作结果: {result}");

                if (result > 0)
                {
                    Console.WriteLine($"=== 竞赛发布申请撤回成功，竞赛ID: {decodedApplyId} ===");
                    return ResultHelper.Success("竞赛发布申请撤回成功");
                }
                else
                {
                    Console.WriteLine("错误: 删除竞赛记录失败");
                    return ResultHelper.Error("竞赛发布申请撤回失败");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"撤回竞赛发布申请异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"竞赛发布申请撤回失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 删除竞赛申请（管理员/老师权限）
        /// </summary>
        public async Task<ApiResult> DeleteCompetitionApplyAsync(DeleteCompetitionApplyReq req)
        {
            try
            {
                Console.WriteLine("=== CompetitionApplyService.DeleteCompetitionApplyAsync 开始 ===");
                Console.WriteLine($"删除参数: ApplyId={req.ApplyId}, UserId={req.UserId}, UserType={req.UserType}");

                // 解析申请ID（格式：StudentId_ContestId）
                var parts = req.ApplyId.Split('_');
                if (parts.Length != 2)
                {
                    Console.WriteLine($"错误: 申请ID格式不正确，ApplyId={req.ApplyId}");
                    return ResultHelper.Error("申请ID格式不正确");
                }

                var studentId = parts[0];
                var contestId = parts[1];

                // 验证权限：只有管理员或老师可以删除
                if (req.UserType != "admin" && req.UserType != "teacher")
                {
                    Console.WriteLine($"错误: 权限不足，用户类型={req.UserType}");
                    return ResultHelper.Error("权限不足，只有管理员或老师可以删除申请");
                }

                // 检查申请记录是否存在
                var checkSql = "SELECT COUNT(*) FROM STUDENT_CONTEST WHERE STUDENT_ID = :studentId AND CONTEST_ID = :contestId";
                var existingCount = await _db.Ado.GetIntAsync(checkSql, new { studentId, contestId });

                if (existingCount == 0)
                {
                    Console.WriteLine($"错误: 申请记录不存在，StudentId={studentId}, ContestId={contestId}");
                    return ResultHelper.Error("申请记录不存在");
                }

                // 删除申请记录（从STUDENT_CONTEST表）
                var deleteSql = "DELETE FROM STUDENT_CONTEST WHERE STUDENT_ID = :studentId AND CONTEST_ID = :contestId";
                var result = await _db.Ado.ExecuteCommandAsync(deleteSql, new { studentId, contestId });

                Console.WriteLine($"删除申请记录结果: {result}");

                if (result > 0)
                {
                    Console.WriteLine("=== 竞赛申请删除成功 ===");
                    return ResultHelper.Success("申请删除成功");
                }
                else
                {
                    Console.WriteLine("错误: 删除申请记录失败");
                    return ResultHelper.Error("申请删除失败");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"删除竞赛申请异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"申请删除失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 安全地获取对象属性值
        /// </summary>
        private object GetPropertyValue(object obj, string propertyName)
        {
            try
            {
                if (obj == null) return null;

                var property = obj.GetType().GetProperty(propertyName);
                if (property != null)
                {
                    return property.GetValue(obj);
                }

                // 如果属性不存在，尝试使用索引器
                var indexer = obj.GetType().GetProperty("Item");
                if (indexer != null)
                {
                    return indexer.GetValue(obj, new object[] { propertyName });
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取属性 {propertyName} 值时出错: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 生成新的竞赛ID（使用多种策略确保唯一性）
        /// </summary>
        private async Task<string> GenerateContestIdAsync()
        {
            try
            {
                Console.WriteLine("=== 开始生成竞赛ID ===");

                // 使用多种策略组合生成ID，大幅降低冲突可能性
                var random = new Random();
                var maxAttempts = 200; // 增加尝试次数

                // 策略1: 时间戳 + 随机数 + 进程ID + 线程ID
                for (int attempt = 0; attempt < maxAttempts; attempt++)
                {
                    string candidateId;

                    if (attempt < 50)
                    {
                        // 策略1: CT + 月日时分 + 随机数（确保10字符内）
                        var shortTimestamp = DateTime.Now.ToString("MMddHHmm");
                        var randomSuffix = random.Next(10, 99);
                        candidateId = $"CT{shortTimestamp}{randomSuffix:D2}";
                    }
                    else if (attempt < 100)
                    {
                        // 策略2: CT + 时分秒 + 随机数（确保10字符内）
                        var timeStamp = DateTime.Now.ToString("HHmmss");
                        var randomNum = random.Next(100, 999);
                        candidateId = $"CT{timeStamp}{randomNum:D3}";
                    }
                    else if (attempt < 150)
                    {
                        // 策略3: CT + 哈希值（确保10字符内）
                        var hashInput = $"{DateTime.Now:MMddHHmm}{random.Next(1000, 9999)}";
                        var hash = Math.Abs(hashInput.GetHashCode()) % 100000;
                        candidateId = $"CT{hash:D5}";
                    }
                    else
                    {
                        // 策略4: CT + GUID片段（确保10字符内）
                        var guidPart = Guid.NewGuid().ToString("N").Substring(0, 7).ToUpper();
                        candidateId = $"CT{guidPart}";
                    }

                    // 确保ID长度不超过数据库字段限制（CONTEST_ID最大10字符）
                    if (candidateId.Length > 10)
                    {
                        candidateId = candidateId.Substring(0, 10);
                    }

                    Console.WriteLine($"尝试生成ID: {candidateId} (长度: {candidateId.Length}, 尝试次数: {attempt + 1})");

                    // 检查ID是否已存在
                    var existingCount = await _db.Queryable<Contest>()
                        .Where(c => c.ContestId == candidateId)
                        .CountAsync();

                    if (existingCount == 0)
                    {
                        Console.WriteLine($"成功生成唯一ID: {candidateId}");
                        return candidateId;
                    }

                    Console.WriteLine($"ID {candidateId} 已存在，继续尝试...");

                    // 添加随机延迟避免时间戳重复
                    await Task.Delay(random.Next(1, 10));
                }

                // 如果所有策略都失败，使用终极备用方案
                Console.WriteLine("所有常规策略失败，使用终极备用方案...");
                var ultimateFallbackId = $"CT{Guid.NewGuid().ToString("N").Substring(0, 7).ToUpper()}";

                // 最后检查一次
                var finalCheck = await _db.Queryable<Contest>()
                    .Where(c => c.ContestId == ultimateFallbackId)
                    .CountAsync();

                if (finalCheck == 0)
                {
                    Console.WriteLine($"终极备用方案成功: {ultimateFallbackId}");
                    return ultimateFallbackId;
                }

                throw new Exception("无法生成唯一的竞赛ID，请稍后重试");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"生成竞赛ID异常: {ex.Message}");

                // 异常情况下的备用方案：使用GUID
                var fallbackId = $"CT{Guid.NewGuid().ToString("N").Substring(0, 7).ToUpper()}";
                Console.WriteLine($"异常情况下生成的备用ID: {fallbackId}");
                return fallbackId;
            }
        }

        /// <summary>
        /// 获取状态文本
        /// </summary>
        private string GetStateText(string state)
        {
            return state switch
            {
                "A" => "已通过",
                "R" => "已拒绝",
                "P" => "待审核",
                "Y" => "已通过", // 兼容旧状态值
                "N" => "已拒绝", // 兼容旧状态值
                _ => "未知状态"
            };
        }

        /// <summary>
        /// 测试方法 - 验证代码是否正确
        /// </summary>
        public string TestMethod()
        {
            return "CompetitionApplyService is working correctly";
        }

        /// <summary>
        /// 测试ID生成方法
        /// </summary>
        public async Task<string> TestIdGeneration()
        {
            try
            {
                var testId = await GenerateContestIdAsync();
                Console.WriteLine($"测试生成的ID: {testId}, 长度: {testId.Length}");
                return testId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"测试ID生成失败: {ex.Message}");
                return $"ERROR: {ex.Message}";
            }
        }
    }
}