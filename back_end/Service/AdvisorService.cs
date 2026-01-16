using Interface;
using Model.Dto.Advisor;
using Model.Entitys;
using SqlSugar;

namespace Service
{
    public class AdvisorService : IAdvisorService
    {
        private readonly ISqlSugarClient _db;

        public AdvisorService(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<List<AdvisorQueryRes>> GetAdvisorListAsync(AdvisorQueryReq req)
        {
            try
            {
                Console.WriteLine($"开始查询导师列表，参数: 教师ID={req.TeacherId}, 教师姓名={req.TeacherName}");

                // 首先获取导师基本信息
                var baseQuery = _db.Queryable<IsTeacher, Teacher, Major>(
                    (ist, t, m) => new object[]
                    {
                JoinType.Left, ist.TeacherId.Trim() == t.TeacherId.Trim(),
                JoinType.Left, t.MajorId.Trim() == m.MajorId.Trim()
                    });

                // 应用筛选条件
                if (!string.IsNullOrEmpty(req.TeacherId))
                    baseQuery = baseQuery.Where((ist, t, m) => t.TeacherId.Trim() == req.TeacherId.Trim());

                if (!string.IsNullOrEmpty(req.TeacherName))
                    baseQuery = baseQuery.Where((ist, t, m) => t.TeacherName != null &&
                        t.TeacherName.Trim().Contains(req.TeacherName.Trim()));

                // 获取学生数量统计
                var studentCountQuery = _db.Queryable<IsStudent>()
                    .GroupBy(iss => iss.InstructorId)
                    .Select(iss => new
                    {
                        InstructorId = iss.InstructorId,
                        StudentCount = SqlFunc.AggregateCount(iss.StudentId)
                    });

                // 使用子查询方式获取学生数量
                var result = await baseQuery
                    .Select((ist, t, m) => new AdvisorQueryRes
                    {
                        TeacherId = t.TeacherId ?? "",
                        TeacherName = t.TeacherName ?? "",
                        MajorId = t.MajorId ?? "",
                        MajorName = m.Name ?? "",
                        StartYear = t.StartYear != null ? t.StartYear.ToString() : "",
                        Telephone = t.Telephone,
                        Email = t.Email,
                        Information = t.Information,
                        StudentCount = SqlFunc.Subqueryable<IsStudent>()
                            .Where(iss => iss.InstructorId.Trim() == t.TeacherId.Trim())
                            .Count()
                    })
                    .ToListAsync();

                Console.WriteLine($"查询完成，共找到 {result.Count} 个导师");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询导师列表失败: {ex.Message}");
                throw new Exception($"查询导师列表失败: {ex.Message}");
            }
        }
        public async Task<AdvisorQueryRes?> GetAdvisorDetailAsync(string teacherId)
        {
            try
            {
                Console.WriteLine($"开始查询导师信息，参数: 教师ID={teacherId}");

                // 参数验证
                if (string.IsNullOrWhiteSpace(teacherId))
                    throw new ArgumentException("教师ID不能为空");

                // 获取导师基本信息
                var result = await _db.Queryable<IsTeacher, Teacher, Major>(
                        (ist, t, m) => new object[]
                        {
                    JoinType.Left, ist.TeacherId.Trim() == t.TeacherId.Trim(),
                    JoinType.Left, t.MajorId.Trim() == m.MajorId.Trim()
                        })
                    .Where((ist, t, m) => t.TeacherId.Trim() == teacherId.Trim())
                    .Select((ist, t, m) => new AdvisorQueryRes
                    {
                        TeacherId = t.TeacherId ?? "",
                        TeacherName = t.TeacherName ?? "",
                        MajorId = t.MajorId ?? "",
                        MajorName = m.Name ?? "",
                        StartYear = t.StartYear != null ? t.StartYear.ToString() : "",
                        Telephone = t.Telephone,
                        Email = t.Email,
                        Information = t.Information,
                        StudentCount = SqlFunc.Subqueryable<IsStudent>()
                            .Where(iss => iss.InstructorId.Trim() == t.TeacherId.Trim())
                            .Count()
                    })
                    .FirstAsync(); // 使用 FirstAsync 而不是 FirstOrDefaultAsync

                Console.WriteLine($"成功查询到导师信息: {result.TeacherName}");
                return result;
            }
            catch (Exception ex)
            {
                // 处理未找到记录的情况
                if (ex.Message.Contains("Sequence contains no elements"))
                {
                    Console.WriteLine($"未找到ID为 {teacherId} 的导师");
                    return null;
                }

                Console.WriteLine($"查询导师信息失败: {ex.Message}");
                throw new Exception($"查询导师信息失败: {ex.Message}");
            }
        }

        public async Task<List<AdvisorQueryRes>> GetAdvisorByMajorAsync(string majorId)
        {
            try
            {
                var result = await _db.Queryable<Teacher, Major, InstructorApply>(
                    (t, m, ia) => new object[]
                    {
                        JoinType.Left, t.MajorId.Trim() == m.MajorId.Trim(),
                        JoinType.Left, t.TeacherId.Trim() == ia.TeacherId.Trim()
                    })
                    .Where((t, m, ia) => t.MajorId.Trim() == majorId.Trim())
                    .Select((t, m, ia) => new AdvisorQueryRes
                    {
                        TeacherId = t.TeacherId ?? "",
                        TeacherName = t.TeacherName ?? "",
                        MajorId = t.MajorId ?? "",
                        MajorName = m.Name ?? "",
                        StartYear = t.StartYear != null ? t.StartYear.ToString() : "",
                        Telephone = t.Telephone,
                        Email = t.Email,
                        Information = t.Information,
                        Status = ia.FinalDecision ?? "未申请",
                        ApplyTime = ia.ApplyTime.ToString("yyyy-MM-dd"),
                        ReviewComments = ia.ReviewComments,
                        StudentCount = 0
                    })
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"根据专业查询导师失败: {ex.Message}");
                throw new Exception($"根据专业查询导师失败: {ex.Message}");
            }
        }

        public async Task<List<AdvisorQueryRes>> GetAdvisorByStatusAsync(string status)
        {
            try
            {
                var result = await _db.Queryable<Teacher, Major, InstructorApply>(
                    (t, m, ia) => new object[]
                    {
                        JoinType.Left, t.MajorId.Trim() == m.MajorId.Trim(),
                        JoinType.Left, t.TeacherId.Trim() == ia.TeacherId.Trim()
                    })
                    .Where((t, m, ia) => ia.FinalDecision != null && ia.FinalDecision.Trim() == status.Trim())
                    .Select((t, m, ia) => new AdvisorQueryRes
                    {
                        TeacherId = t.TeacherId ?? "",
                        TeacherName = t.TeacherName ?? "",
                        MajorId = t.MajorId ?? "",
                        MajorName = m.Name ?? "",
                        StartYear = t.StartYear != null ? t.StartYear.ToString() : "",
                        Telephone = t.Telephone,
                        Email = t.Email,
                        Information = t.Information,
                        Status = ia.FinalDecision ?? "",
                        ApplyTime = ia.ApplyTime.ToString("yyyy-MM-dd"),
                        ReviewComments = ia.ReviewComments,
                        StudentCount = 0
                    })
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"根据状态查询导师失败: {ex.Message}");
                throw new Exception($"根据状态查询导师失败: {ex.Message}");
            }
        }
    }
}
