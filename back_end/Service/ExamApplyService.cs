using Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Model.Dto.ExamApply;
using Model.Entitys;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Service
{
    public class ExamApplyService : IExamApplyService
    {
        private readonly ISqlSugarClient _db;
        private readonly ILogger<ExamApplyService> _logger;
        private readonly string _encryptionKey;

        public ExamApplyService(ISqlSugarClient db, ILogger<ExamApplyService> logger, IConfiguration configuration)
        {
            _db = db;
            _logger = logger;
            //从 配置文件（appsettings.json）读取密钥，如果找不到配置则抛出异常
            _encryptionKey = configuration["EncryptionSettings:FileEncryptionKey"] ?? throw new ArgumentNullException("FileEncryptionKey is not configured.");
        }

        // 获取老师的申请列表
        public async Task<List<ExamApplyRes>> GetApplyListByTeacher(string teacherId)
        {
            _logger.LogInformation("正在为教师 {teacherId} 查询考试申请列表", teacherId);
 
            var initialList = await _db.Queryable<ExamApply>()
                .LeftJoin<Course>((ea, c) => ea.CourseId == c.CourseId)
                .LeftJoin<TimeSlot>((ea, c, ts) => ea.TimeSlotId == ts.TimeSlotId)
                .LeftJoin<Classroom>((ea, c, ts, cr) => ea.ClassroomId == cr.ClassroomId)
                .LeftJoin<Building>((ea, c, ts, cr, b) => cr.BuildingId == b.BuildingId)
                .Where(ea => ea.Information.Contains($"教师ID[{teacherId}]"))
                .Select((ea, c, ts, cr, b) => new
                {
                    ea.ApplyId,
                    CourseName = c.Name,
                    Information = ea.Information, // 先取出完整的 Information
                    BuildingName = b.Name,
                    RoomNumber = cr.RoomNumber,
                    Status = ea.State,
                    ApplyDate = ea.ApplyDate,
                    ProposedTime = ts.StartTime,
                    PaperFileName = ea.PaperFileName
                })
                .OrderBy("APPLY_DATE DESC") // 按申请日期降序排序
                .ToListAsync();

            // 提取所有教学班ID
            // 班级名称不在ExamApply表中，需要单独处理
            var allClassIds = initialList.Select(item => ParseClassId(item.Information))
                                         .Where(id => id != null)
                                         .Distinct()
                                         .ToList();

            var classNamesMap = new Dictionary<string, string>();
            if (allClassIds.Any())
            {
                // 查询出所有需要的班级ID和名称
                var classNames = await _db.Queryable<Class>()
                                             .In(it => it.ClassId, allClassIds)
                                             .Select(it => new { it.ClassId, it.Name })
                                             .ToListAsync();
                // 转换为字典，方便后续查找
                classNamesMap = classNames
                 .GroupBy(cn => cn.ClassId)
                 .ToDictionary(g => g.Key, g => g.First().Name);
            }

            // 将班级名称映射到每个申请项
            return initialList.Select(item =>
            {
                var classId = ParseClassId(item.Information);
                var className = classId != null && classNamesMap.ContainsKey(classId)
                                ? classNamesMap[classId]
                                : "班级信息解析失败";
                return new ExamApplyRes
                {
                    ApplyId = item.ApplyId,
                    CourseName = item.CourseName,
                    ClassName = className,
                    Location = !string.IsNullOrEmpty(item.BuildingName) && !string.IsNullOrEmpty(item.RoomNumber)
                       ? $"{item.BuildingName} {item.RoomNumber}"
                       : "待定",
                    Status = item.Status,
                    ApplyDate = item.ApplyDate,
                    ProposedTime = item.ProposedTime,
                    PaperFileName = item.PaperFileName,
                };
            }).ToList();
        }

        // 使用正则表达式从 Information 字符串中提取班级ID
        private string ParseClassId(string information)
        {
            if (string.IsNullOrEmpty(information)) return null;
            // 正则表达式匹配 "教学班[班级ID]" 的格式
            var match = Regex.Match(information, @"教学班\[(.*?)\]");
            return match.Success ? match.Groups[1].Value : null;
        }

        // 下载试卷文件
        public async Task<(byte[] fileContents, string fileName)> DownloadPaper(string applyId)
        {
            // 根据 applyId 查询文件
            var apply = await _db.Queryable<ExamApply>()
                .Where(ea => ea.ApplyId == applyId)
                .Select(ea => new { ea.Paper, ea.PaperFileName })
                .FirstAsync();

            if (apply == null || apply.Paper == null)
            {
                return (null, null);
            }
            try
            {
                // 调用加密帮助类，使用密钥对数据库中的二进制数据进行解密
                var decryptedFileBytes = EncryptionHelper.Decrypt(apply.Paper, _encryptionKey);
                return (decryptedFileBytes, apply.PaperFileName ?? "download");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "解密文件失败, ApplyId: {applyId}", applyId);
                // 如果解密失败，返回 null，防止程序崩溃
                return (null, null);
            }
        }

        // 获取老师的课程列表 (用于填充申请弹窗)
        public async Task<List<TeacherCourseRes>> GetCoursesByTeacher(string teacherId)
        {
            var teaches = await _db.Queryable<Teaches>()
                .LeftJoin<Course>((t, c) => t.CourseId == c.CourseId)
                .LeftJoin<Class>((t, c, cl) => t.ClassId == cl.ClassId && t.CourseId == cl.CourseId && t.Semester == cl.Semester && t.Year == cl.Year)
                .Where(t => t.TeacherId.Trim() == teacherId)
                .Select((t, c, cl) => new
                {
                    CourseId = t.CourseId,
                    CourseName = c.Name,
                    ClassId = t.ClassId,
                    ClassName = cl.Name
                })
                .ToListAsync();

            // 过滤掉课程名或班级名为空的记录，并按课程分组
            var result = teaches
                .Where(t => t.CourseName != null && t.ClassName != null)
                .GroupBy(t => new { t.CourseId, t.CourseName })
                .Select(g => new TeacherCourseRes
                {
                    CourseId = g.Key.CourseId,
                    CourseName = g.Key.CourseName,
                    Classes = g.Select(i => new ClassInfo { ClassId = i.ClassId, ClassName = i.ClassName }).ToList()
                }).ToList();

            return result;
        }

        // 创建新的考试申请
        public async Task<bool> CreateApply(ExamApplyCreateReq req, string teacherId)
        {
            try
            {
                // 创建 TimeSlot
                var latestTimeSlot = await _db.Queryable<TimeSlot>()
                              .OrderBy(ts => ts.TimeSlotId, OrderByType.Desc)
                              .FirstAsync();
                var nextIdNumber = 1;
                Console.WriteLine($"时间戳是{latestTimeSlot.TimeSlotId.ToString()}");
                if (latestTimeSlot != null)
                {
                    var numericPart = latestTimeSlot.TimeSlotId;
                    if (int.TryParse(numericPart, out var lastIdNumber))
                    {
                        nextIdNumber = lastIdNumber + 1;
                    }
                }
                var timeSlotId = "TS" + nextIdNumber.ToString("D5");

                // 处理时区: 将前端传来的UTC时间转换为服务器本地时间
                var localExamTime = req.ExamTime.ToLocalTime();
                var newTimeSlot = new TimeSlot
                {
                    TimeSlotId = timeSlotId,
                    Day = "0",
                    StartTime = localExamTime,
                    EndTime = localExamTime.AddMinutes(req.ExamDuration)
                };
                await _db.Storageable(newTimeSlot).ExecuteCommandAsync();

                // 创建考试申请
                var apply = new ExamApply
                {
                    ApplyId = teacherId.Trim() + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper(),
                    CourseId = req.CourseId,
                    ClassroomId = req.ClassroomId,
                    Semester = req.Semester,
                    Year = req.Year,
                    Information = $"教师ID[{teacherId}]为课程[{req.CourseId}]的教学班[{req.ClassId}]申请在教室[{req.ClassroomId}]进行{req.ExamType}({req.BookType}), 时长{req.ExamDuration}分钟",
                    ApplyDate = DateTime.Now,
                    State = "P",// 初始状态为 "处理中"
                    TimeSlotId = newTimeSlot.TimeSlotId,
                    PaperFileName = req.PaperFile?.FileName
                };

                // 如果有上传的试卷文件，进行加密处理后存储
                if (req.PaperFile != null && req.PaperFile.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await req.PaperFile.CopyToAsync(memoryStream);
                        var originalFileBytes = memoryStream.ToArray();

                        // 调用加密帮助类，用密钥加密文件内容
                        var encryptedFileBytes = EncryptionHelper.Encrypt(originalFileBytes, _encryptionKey);
                        apply.Paper = encryptedFileBytes;// 把加密后的数据存进去
                    }
                }

                var result = await _db.Insertable(apply).ExecuteCommandAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建考试申请失败");
                return false;
            }
        }

        // 获取所有教学楼
        public async Task<List<Building>> GetBuildings()
        {
            return await _db.Queryable<Building>().ToListAsync();
        }

        // 根据时间范围和教学楼，获取所有空闲的教室
        public async Task<List<Classroom>> GetAvailableClassrooms(DateTime startTime, int duration, string buildingId)
        {
            var endTime = startTime.AddMinutes(duration);

            // 找到在指定时间段内已经被占用的教室ID
            var occupiedClassroomIds = await _db.Queryable<ExamApply>()
                .LeftJoin<TimeSlot>((ea, ts) => ea.TimeSlotId == ts.TimeSlotId)
                .Where((ea, ts) =>
                    ea.State != "N" && // 排除已拒绝的申请
                    ts.StartTime < endTime && ts.EndTime > startTime)
                .Select(ea => ea.ClassroomId)
                .ToListAsync();

            // 查询指定教学楼下，所有未被占用的教室
            var availableClassrooms = await _db.Queryable<Classroom>()
                .Where(c => c.BuildingId == buildingId && !occupiedClassroomIds.Contains(c.ClassroomId))
                .ToListAsync();

            return availableClassrooms;
        }

        public async Task<bool> CancelApply(string applyId)
        {
            try
            {
                // 为了避免产生孤立数据，先根据 applyId 找到关联的 TimeSlotId
                var timeSlotId = await _db.Queryable<ExamApply>()
                                          .Where(ea => ea.ApplyId == applyId && ea.State == "P") // 确保只能取消"审核中"的申请
                                          .Select(ea => ea.TimeSlotId)
                                          .FirstAsync();

                if (string.IsNullOrEmpty(timeSlotId))
                {
                    // 如果找不到或者状态不是 "P"，说明不能取消
                    _logger.LogWarning("尝试取消一个不存在或状态不符的申请，ApplyId: {applyId}", applyId);
                    return false;
                }

                // 使用事务来确保两步操作要么都成功，要么都失败
                var result = await _db.Ado.UseTranAsync(async () =>
                {

                    await _db.Deleteable<ExamApply>().In(applyId).ExecuteCommandAsync();

                    await _db.Deleteable<TimeSlot>().In(timeSlotId).ExecuteCommandAsync();
                });

                return result.IsSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取消申请时发生异常，ApplyId: {applyId}", applyId);
                return false;
            }
        }
    }
}