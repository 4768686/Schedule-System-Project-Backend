using Interface;
using Microsoft.Extensions.Logging;
using Model.Dto.Profile;
using Model.Entitys;
using SqlSugar;
using System;
using System.Threading.Tasks;

namespace Service
{
    public class ProfileService : IProfileService
    {
        private readonly ISqlSugarClient _db;
        private readonly ILogger<ProfileService> _logger;

        public ProfileService(ISqlSugarClient db, ILogger<ProfileService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<ProfileDto> GetUserProfileAsync(string userId, string userType)
        {
            try
            {
                // 统一转换为数字类型判断，与前端保持一致
                if (!int.TryParse(userType, out int type))
                {
                    throw new Exception("用户类型格式不正确");
                }

                // 根据用户类型查询不同信息（2=教师，3=学生）
                if (type == 3) // 学生
                {
                    return await GetStudentProfileAsync(userId);
                }
                else if (type == 2) // 教师
                {
                    return await GetTeacherProfileAsync(userId);
                }
                else // 管理员或其他类型
                {
                    return await GetUserBasicProfileAsync(userId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户个人信息失败，用户ID：{0}，用户类型：{1}", userId, userType);
                throw;
            }
        }

        private async Task<ProfileDto> GetStudentProfileAsync(string studentId)
        {
            // 新增：查询学生头像（从Photos表）
            var studentPhoto = await _db.Queryable<Photos>()
                .Where(p => p.Id == studentId && p.Type == "STUDENT") // 假设Type=STUDENT代表学生头像
                .Select(p => p.Photo)
                .FirstAsync();

            var student = await _db.Queryable<Student>()
                .LeftJoin<Major>((s, m) => s.MajorId == m.MajorId)
                .LeftJoin<Users>((s, m, u) => s.Id == u.Id)
                .Where(s => s.Id == studentId)
                .Select((s, m, u) => new ProfileDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    NickName = u.NickName,
                    UserType = 3,
                    Email = s.Email,
                    Telephone = s.Telephone,
                    MajorName = m.Name,
                    StartYear = s.StartYear,
                    EndYear = s.EndYear,
                    Gpa = s.Gpa,
                    AttemptedCredit = s.AttemptedCredit,
                    EarnedCredit = s.EarnedCredit,
                    Information = s.Information,
                    // 新增：头像字段（Base64格式，便于前端处理）
                    Avatar = studentPhoto != null ? Convert.ToBase64String(studentPhoto) : null
                })
                .FirstAsync();

            return student ?? throw new Exception("未找到学生信息");
        }

        private async Task<ProfileDto> GetTeacherProfileAsync(string teacherId)
        {
            // 1. 统计当前授课数（从Teaches表：教师ID关联的记录数）
            var courseCount = await _db.Queryable<Teaches>()
                .Where(t => t.TeacherId == teacherId)
                .CountAsync();

            // 2. 统计指导学生数（从IsStudent表：导师ID关联的记录数）
            var studentCount = await _db.Queryable<IsStudent>()
                .Where(s => s.InstructorId == teacherId)
                .CountAsync();

            // 3. 查询教师头像（从Photos表）
            var teacherPhoto = await _db.Queryable<Photos>()
                .Where(p => p.Id == teacherId && p.Type == "TEACHER") // Type=TEACHER代表教师头像
                .Select(p => p.Photo)
                .FirstAsync();

            var teacher = await _db.Queryable<Teacher>()
                .LeftJoin<Major>((t, m) => t.MajorId == m.MajorId)
                .LeftJoin<Users>((t, m, u) => t.TeacherId == u.Id)
                .Where(t => t.TeacherId == teacherId)
                .Select((t, m, u) => new ProfileDto
                {
                    Id = t.TeacherId,
                    Name = t.TeacherName,
                    NickName = u.NickName,
                    UserType = 2,
                    Email = t.Email,
                    Telephone = t.Telephone,
                    MajorName = m.Name,
                    StartYear = t.StartYear,
                    WorkYear = t.WorkYear,
                    Information = t.Information,
                    // 新增：教师专属字段
                    CourseCount = courseCount, // 当前授课数
                    StudentCount = studentCount, // 指导学生数
                    Title = t.Level, // 职称（Teacher表的Level字段）
                    // 新增：头像字段（Base64格式）
                    Avatar = teacherPhoto != null ? Convert.ToBase64String(teacherPhoto) : null
                })
                .FirstAsync();

            return teacher ?? throw new Exception("未找到教师信息");
        }


        private async Task<ProfileDto> GetUserBasicProfileAsync(string userId)
        {
            var user = await _db.Queryable<Users>()
                .Where(u => u.Id == userId)
                .Select(u => new ProfileDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    NickName = u.NickName,
                    UserType = u.UserType,
                    Email = u.Email
                })
                .FirstAsync();

            return user ?? throw new Exception("未找到用户信息");
        }

        // 生成10位随机字母数字组合的唯一ID
        private string Generate10DigitApplyId()
        {
            // 字符集：包含数字和大小写字母，确保ID多样性
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            // 生成10位随机字符串
            return new string(Enumerable.Repeat(chars, 10)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public async Task<bool> SubmitUpdateApplyAsync(UpdateInformationApplyDto dto)
        {
            try
            {
                // 生成唯一的申请ID
                string applyId = Generate10DigitApplyId();

                string types = "";
                if(dto.UserType == "2")
                {
                    types = "教师";
                }
                else if(dto.UserType == "3")
                {
                    types = "学生";
                }
                else
                {
                    types = "其他";
                }

                    // 转换Base64图片为字节数组（如果有）
                    byte[]? newPhotoBytes = null;
                if (!string.IsNullOrEmpty(dto.NewPhoto))
                {
                    newPhotoBytes = Convert.FromBase64String(dto.NewPhoto);
                }

                // 创建申请实体
                var apply = new UpdateInformationApply
                {
                    ApplyId = applyId,
                    ApplicantId = dto.UserId,
                    ApplicantType = types,
                    ApplyTime = DateTime.Now,
                    Information = dto.Information,
                    NewProfile = dto.NewProfile,
                    NewPhoto = newPhotoBytes,
                    FinalDecision = "P" // 默认处理中
                };

                // 插入数据库
                await _db.Insertable(apply).ExecuteCommandAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "提交个人信息修改申请失败，用户ID：{0}", dto.UserId);
                throw;
            }
        }
    }
}