using Interface;
using Model.Dto.AdvisorInfo;
using Model.Entitys;
using SqlSugar;
using System;
using System.Threading.Tasks;

namespace Service
{
    /// <summary>
    /// 导师信息编辑服务实现
    /// </summary>
    public class AdvisorInfoService : IAdvisorInfoService
    {
        private readonly ISqlSugarClient _db;

        public AdvisorInfoService(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<AdvisorInfoRes?> GetAdvisorInfoByIdAsync(string teacherId)
        {
            try
            {
                Console.WriteLine($"开始获取导师信息，教师ID: {teacherId}");

                // 先检查数据库中是否有教师数据
                var teacherCount = await _db.Queryable<Teacher>().CountAsync();
                Console.WriteLine($"数据库中教师总数: {teacherCount}");

                if (teacherCount > 0)
                {
                    // 获取前几个教师的ID作为示例
                    var sampleTeachers = await _db.Queryable<Teacher>()
                        .Select(t => new { t.TeacherId, t.TeacherName })
                        .Take(5)
                        .ToListAsync();
                    
                    Console.WriteLine("数据库中的教师示例:");
                    foreach (var sampleTeacher in sampleTeachers)
                    {
                        Console.WriteLine($"  TeacherId: '{sampleTeacher.TeacherId}', TeacherName: '{sampleTeacher.TeacherName}'");
                    }
                }

                // 尝试直接查询教师表
                var teacher = await _db.Queryable<Teacher>()
                    .Where(t => t.TeacherId != null && t.TeacherId.Trim() == teacherId.Trim())
                    .FirstAsync();

                // 如果没找到，尝试查找包含该数字的教师ID（处理前端传递"1"但数据库中是"T001"的情况）
                if (teacher == null && int.TryParse(teacherId, out int teacherNumber))
                {
                    Console.WriteLine($"尝试查找包含数字 {teacherNumber} 的教师ID...");
                    teacher = await _db.Queryable<Teacher>()
                        .Where(t => t.TeacherId != null && t.TeacherId.Trim().Contains(teacherNumber.ToString()))
                        .FirstAsync();
                    
                    if (teacher != null)
                    {
                        Console.WriteLine($"通过数字匹配找到教师: TeacherId='{teacher.TeacherId}', TeacherName='{teacher.TeacherName}'");
                    }
                }

                if (teacher == null)
                {
                    Console.WriteLine($"在教师表中未找到ID为 '{teacherId}' 的教师");
                    return null;
                }

                Console.WriteLine($"找到教师: TeacherId='{teacher.TeacherId}', TeacherName='{teacher.TeacherName}', MajorId='{teacher.MajorId}'");

                // 如果有专业ID，查询专业信息
                Major? major = null;
                if (!string.IsNullOrEmpty(teacher.MajorId))
                {
                    major = await _db.Queryable<Major>()
                        .Where(m => m.MajorId != null && m.MajorId.Trim() == teacher.MajorId.Trim())
                        .FirstAsync();
                    
                    if (major != null)
                    {
                        Console.WriteLine($"找到专业: MajorId='{major.MajorId}', Name='{major.Name}'");
                    }
                    else
                    {
                        Console.WriteLine($"未找到专业ID为 '{teacher.MajorId}' 的专业");
                    }
                }

                var result = new AdvisorInfoRes
                {
                    TeacherId = teacher.TeacherId?.Trim() ?? "",
                    TeacherName = teacher.TeacherName?.Trim() ?? "",
                    MajorName = major?.Name?.Trim() ?? "",
                    Information = teacher.Information?.Trim(),
                    Telephone = teacher.Telephone?.Trim(),
                    Email = teacher.Email?.Trim()
                };

                Console.WriteLine($"获取导师信息完成，结果: 成功");
                Console.WriteLine($"返回数据: TeacherId='{result.TeacherId}', TeacherName='{result.TeacherName}', MajorName='{result.MajorName}'");
                
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取导师信息失败: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return null;
            }
        }

        public async Task<bool> UpdateAdvisorInfoAsync(string teacherId, AdvisorInfoReq req)
        {
            try
            {
                Console.WriteLine($"开始更新导师信息，教师ID: {teacherId}");

                var teacher = await _db.Queryable<Teacher>()
                    .Where(t => t.TeacherId != null && t.TeacherId.Trim() == teacherId.Trim())
                    .FirstAsync();

                // 如果没找到，尝试查找包含该数字的教师ID（处理前端传递"1"但数据库中是"T001"的情况）
                if (teacher == null && int.TryParse(teacherId, out int teacherNumber))
                {
                    Console.WriteLine($"尝试查找包含数字 {teacherNumber} 的教师ID...");
                    teacher = await _db.Queryable<Teacher>()
                        .Where(t => t.TeacherId != null && t.TeacherId.Trim().Contains(teacherNumber.ToString()))
                        .FirstAsync();
                    
                    if (teacher != null)
                    {
                        Console.WriteLine($"通过数字匹配找到教师: TeacherId='{teacher.TeacherId}', TeacherName='{teacher.TeacherName}'");
                    }
                }

                if (teacher == null)
                {
                    Console.WriteLine($"未找到教师ID为 {teacherId} 的教师");
                    return false;
                }

                // 更新导师信息
                Console.WriteLine($"更新前 - TeacherName: '{teacher.TeacherName}', Information: '{teacher.Information}', Telephone: '{teacher.Telephone}', Email: '{teacher.Email}'");
                Console.WriteLine($"请求数据 - TeacherName: '{req.TeacherName}', Information: '{req.Information}', Telephone: '{req.Telephone}', Email: '{req.Email}'");
                
                teacher.TeacherName = !string.IsNullOrEmpty(req.TeacherName) ? req.TeacherName.Trim() : teacher.TeacherName;
                teacher.Information = !string.IsNullOrEmpty(req.Information) ? req.Information.Trim() : teacher.Information;
                teacher.Telephone = !string.IsNullOrEmpty(req.Telephone) ? req.Telephone.Trim() : teacher.Telephone;
                teacher.Email = !string.IsNullOrEmpty(req.Email) ? req.Email.Trim() : teacher.Email;
                
                Console.WriteLine($"更新后 - TeacherName: '{teacher.TeacherName}', Information: '{teacher.Information}', Telephone: '{teacher.Telephone}', Email: '{teacher.Email}'");

                var updateResult = await _db.Updateable(teacher).ExecuteCommandAsync();
                var success = updateResult > 0;

                Console.WriteLine($"更新导师信息完成，结果: {(success ? "成功" : "失败")}");
                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"更新导师信息失败: {ex.Message}");
                throw new Exception($"更新导师信息失败: {ex.Message}");
            }
        }
    }
}
