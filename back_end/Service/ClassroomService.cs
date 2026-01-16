using Interface;
using Model.Dto.Classroom;
using Model.Entitys;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Service
{
    public class ClassroomService : IClassroomService
    {
        private readonly ISqlSugarClient _db;

        public ClassroomService(ISqlSugarClient db)
        {
            _db = db;
        }

        private class SemesterWeekInfo
        {
            public string Year { get; set; } = string.Empty;
            public string Semester { get; set; } = string.Empty;
            public int WeekIndex { get; set; }
            public string TimeSlotId { get; set; } = string.Empty;

        }

        public async Task<List<ClassroomUsageRes>> GetClassroomUsageAsync(ClassroomQueryReq req)
        {
            try
            {
                // 日期参数处理日志
                if (string.IsNullOrEmpty(req.Date))
                {
                    req.Date = DateTime.Now.ToString();
                    Console.WriteLine($"请求日期为空，自动填充为当前日期: {req.Date}");
                }
                else
                {
                    Console.WriteLine($"使用请求指定的日期: {req.Date}");
                }

                // 教室基础信息查询准备
                Console.WriteLine($"开始构建教室基础信息查询条件...");
                var classroomQuery = _db.Queryable<Classroom, Building, Campus>(
                    (c, b, campus) => new object[]
                    {
                JoinType.Left, c.BuildingId == b.BuildingId,
                JoinType.Left, b.CId == campus.CId
                    });

                // 条件拼接日志
                if (!string.IsNullOrEmpty(req.CampusId))
                {
                    classroomQuery = classroomQuery.Where((c, b, campus) => campus.CId.Trim() == req.CampusId.Trim());
                    Console.WriteLine($"添加校区筛选条件: CampusId = {req.CampusId.Trim()}");
                }
                if (!string.IsNullOrEmpty(req.BuildingId))
                {
                    classroomQuery = classroomQuery.Where((c, b, campus) => b.BuildingId.Trim() == req.BuildingId.Trim());
                    Console.WriteLine($"添加教学楼筛选条件: BuildingId = {req.BuildingId.Trim()}");
                }
                if (!string.IsNullOrEmpty(req.ClassroomType))
                {
                    classroomQuery = classroomQuery.Where((c, b, campus) => c.Type.Trim() == req.ClassroomType.Trim());
                    Console.WriteLine($"添加教室类型筛选条件: Type = {req.ClassroomType.Trim()}");
                }

                // 执行教室查询并记录结果数量
                Console.WriteLine($"执行教室基础信息查询...");
                var allClassrooms = await classroomQuery
                    .Select((c, b, campus) => new
                    {
                        c.ClassroomId,
                        c.RoomNumber,
                        c.Capacity,
                        c.Type,
                        BuildingName = b.Name,
                        CampusName = campus.Name,
                        
                    })
                    .ToListAsync();
                Console.WriteLine($"教室基础信息查询完成，共获取 {allClassrooms.Count} 个教室记录");
                if (allClassrooms.Count > 0)
                {
                    Console.WriteLine($"示例教室信息: 第一个教室ID={allClassrooms[0].ClassroomId}, 编号={allClassrooms[0].RoomNumber}");
                }

                // 学期和周次信息处理
                Console.WriteLine($"开始获取学期和周次信息（日期: {req.Date}）...");
                var semesterInfo = await GetSemesterAndWeekInfo(req.Date);
                var currentTime = DateTime.Now;
                var timestamp = currentTime.ToUniversalTime().Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
                Console.WriteLine($"===== 当前时间信息^^^^ =====");
                Console.WriteLine($"当前时间: {currentTime:yyyy-MM-dd HH:mm:ss.fff}");
                Console.WriteLine($"时间戳(ms): {semesterInfo.TimeSlotId}");
                Console.WriteLine($"所属学期: {semesterInfo.Year}年第{semesterInfo.Semester}学期");
                Console.WriteLine($"当前周数: 第{semesterInfo.WeekIndex}周");
                Console.WriteLine($"=======================");
                if (semesterInfo.TimeSlotId.Length > 0)
                    req.TimeSlotId = semesterInfo.TimeSlotId;

                if (semesterInfo == null)
                {
                    Console.WriteLine("警告：无法获取有效的学期和周次信息，返回空列表");
                    return new List<ClassroomUsageRes>();
                }
                Console.WriteLine($"成功获取学期信息 - 年份: {semesterInfo.Year}, 学期: {semesterInfo.Semester}, 周次: {semesterInfo.WeekIndex}");

                // 结果集初始化
                const int maxWeek = 22;

                var result = new List<ClassroomUsageRes>();
                Console.WriteLine($"开始检查每个教室的占用状态（共 {allClassrooms.Count} 个教室）...");
                if (string.IsNullOrEmpty(req.Date) || string.IsNullOrEmpty(req.TimeSlotId) || semesterInfo.WeekIndex > maxWeek)
                {
                    Console.WriteLine("日期或时间段ID为空或者不在教学周，跳过占用状态检查");
                }
               
                foreach (var classroom in allClassrooms)
                {
                    //Console.WriteLine($"\n----- 处理教室: ID={classroom.ClassroomId}, 编号={classroom.RoomNumber} -----");
                    var isOccupied = false;
                    CourseInfoRes? courseInfo = null;
                    // 验证时间参数
                    if (string.IsNullOrEmpty(req.Date) || string.IsNullOrEmpty(req.TimeSlotId) || semesterInfo.WeekIndex > maxWeek)
                    {
                        //Console.WriteLine("日期或时间段ID为空或者不在教学周，跳过占用状态检查");
                    }
                    else
                    {
                        Console.WriteLine($"\n----- 处理教室: ID={classroom.ClassroomId}, 编号={classroom.RoomNumber} -----");

                        // 构建占用查询条件
                        Console.WriteLine($"检查该教室在 [日期: {req.Date}, 时间段: {req.TimeSlotId}, 周次: {semesterInfo.WeekIndex}] 的占用情况...");
                        try
                        {
                            // 使用传统的 switch 语句代替 switch 表达式
                            string weekProperty = "";
                            switch (semesterInfo.WeekIndex)
                            {
                                case 1: weekProperty = "Week_1"; break;
                                case 2: weekProperty = "Week_2"; break;
                                case 3: weekProperty = "Week_3"; break;
                                case 4: weekProperty = "Week_4"; break;
                                case 5: weekProperty = "Week_5"; break;
                                case 6: weekProperty = "Week_6"; break;
                                case 7: weekProperty = "Week_7"; break;
                                case 8: weekProperty = "Week_8"; break;
                                case 9: weekProperty = "Week_9"; break;
                                case 10: weekProperty = "Week_10"; break;
                                case 11: weekProperty = "Week_11"; break;
                                case 12: weekProperty = "Week_12"; break;
                                case 13: weekProperty = "Week_13"; break;
                                case 14: weekProperty = "Week_14"; break;
                                case 15: weekProperty = "Week_15"; break;
                                case 16: weekProperty = "Week_16"; break;
                                case 17: weekProperty = "Week_17"; break;
                                case 18: weekProperty = "Week_18"; break;
                                case 19: weekProperty = "Week_19"; break;
                                case 20: weekProperty = "Week_20"; break;
                                case 21: weekProperty = "Week_21"; break;
                                case 22: weekProperty = "Week_22"; break;
                                default: weekProperty = ""; break;
                            }

                            // 使用原生 SQL 查询
                            string sql = $@"
    SELECT 
        course.Name AS CourseName, 
        cl.Name AS ClassName, 
        u.Name AS TeacherName
    FROM 
        (SELECT * FROM Class_Classroom WHERE Classroom_Id = :ClassroomId AND Year = :Year AND Semester = :Semester) cc
    LEFT JOIN Class cl ON cc.Class_Id = cl.Class_Id AND cc.Course_Id = cl.Course_Id
    LEFT JOIN Course course ON cl.Course_Id = course.Course_Id
    LEFT JOIN Teaches t ON t.Class_Id = cl.Class_Id AND t.Course_Id = cl.Course_Id
    LEFT JOIN Users u ON t.Teacher_Id = u.Id
    LEFT JOIN Class_Time ct ON ct.Class_Id = cl.Class_Id AND ct.Course_Id = cl.Course_Id 
        AND ct.Year = cc.Year AND ct.Semester = cc.Semester
    WHERE 
        INSTR(ct.{weekProperty}, :TimeSlotId) > 0
    AND ROWNUM = 1";

                            var occupiedClass = await _db.Ado.SqlQueryAsync<dynamic>(sql, new
                            {
                                ClassroomId = classroom.ClassroomId,
                                Year = semesterInfo.Year,
                                Semester = semesterInfo.Semester,
                                TimeSlotId = req.TimeSlotId
                            });

                            if (occupiedClass != null && occupiedClass.Count > 0)
                            {
                                isOccupied = true;
                                var firstResult = occupiedClass[0];
                                courseInfo = new CourseInfoRes
                                {
                                    CourseName = firstResult.COURSENAME ?? "未知课程",
                                    ClassName = firstResult.CLASSNAME ?? "未知班级",
                                    TeacherName = firstResult.TEACHERNAME ?? "未知教师"
                                };
                                Console.WriteLine("该教室当前为非空闲状态，关联课程信息: " +
                                                $"课程={courseInfo.CourseName}, 班级={courseInfo.ClassName}, 教师={courseInfo.TeacherName}");
                            }
                            else
                            {
                                Console.WriteLine("该教室当前为空闲状态");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"检查教室占用状态时发生异常: {ex.Message}，堆栈信息: {ex.StackTrace}");
                            continue;
                        }
                    }

                    // 添加结果到列表
                    var resItem = new ClassroomUsageRes
                    {
                        ClassroomId = classroom.ClassroomId,
                        RoomNumber = classroom.RoomNumber,
                        BuildingName = classroom.BuildingName ?? "未知教学楼",
                        CampusName = classroom.CampusName ?? "未知校区",
                        Capacity = classroom.Capacity,
                        Type = classroom.Type ?? "未知类型",
                        IsOccupied = isOccupied,
                        CourseInfo = courseInfo
                    };
                    result.Add(resItem);

                    if (resItem.IsOccupied)
                        Console.WriteLine($"已添加教室结果到返回列表: {resItem.RoomNumber}（{(resItem.IsOccupied ? "非空闲" : "空闲")}）");
                }

                // 方法结束日志
                Console.WriteLine($"\n=== GetClassroomUsageAsync 方法执行完成 ===");
                Console.WriteLine($"总处理教室数量: {allClassrooms.Count}, 最终返回结果数量: {result.Count}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== GetClassroomUsageAsync 方法执行异常 ===");
                Console.WriteLine($"异常消息: {ex.Message}");
                Console.WriteLine($"异常类型: {ex.GetType().Name}");
                Console.WriteLine($"堆栈跟踪: {ex.StackTrace}");
                throw new Exception($"查询教室使用情况失败: {ex.Message}");
            }
        }
        private async Task<SemesterWeekInfo?> GetSemesterAndWeekInfo(string dateStr)
        {
            Console.WriteLine($"解析日期: {dateStr}");
            if (!DateTime.TryParse(dateStr, out var targetDate))
            {
                Console.WriteLine("日期格式无效");
                return null;
            }

            // 核心逻辑：查询所有学期开始时间，找到目标日期所属的学期
            // 条件：学期开始时间 <= 目标日期，且是最近的一个开始时间
            var semesterStartTimes = await _db.Queryable<YearSemesterStartTime>()
                .Where(ys => ys.StartTime <= targetDate) // 只考虑在目标日期之前开始的学期
                .OrderByDescending(ys => ys.StartTime)  // 按开始时间倒序，最近的排前面
                .ToListAsync();

            if (!semesterStartTimes.Any())
            {
                Console.WriteLine("未找到符合条件的学期开始时间记录");
                return null;
            }

            // 取最近的一个学期（第一个元素）
            var matchedSemester = semesterStartTimes.First();
            var semesterStartTime = matchedSemester.StartTime;
            var weekIndex = (int)((targetDate - matchedSemester.StartTime).TotalDays / 7) + 1;
            var year = matchedSemester.Year;
            var semester = matchedSemester.Semester;
            int targetDayOfWeek;
            switch (targetDate.DayOfWeek)
            {
                case DayOfWeek.Monday: targetDayOfWeek = 0; break;
                case DayOfWeek.Tuesday: targetDayOfWeek = 1; break;
                case DayOfWeek.Wednesday: targetDayOfWeek = 2; break;
                case DayOfWeek.Thursday: targetDayOfWeek = 3; break;
                case DayOfWeek.Friday: targetDayOfWeek = 4; break;
                case DayOfWeek.Saturday: targetDayOfWeek = 5; break;
                case DayOfWeek.Sunday: targetDayOfWeek = 6; break;
                default: targetDayOfWeek = -1; break; // 理论上不会走到这里
            }

            var targetTime = targetDate.TimeOfDay;
            Console.WriteLine($"开始匹配时间,!!!{targetDayOfWeek}");
            var matchedTimeSlotList = await _db.Queryable<TimeSlot>()
                .Where(ts =>
                    ts.Day == targetDayOfWeek.ToString()
                )
                .ToListAsync();
            var matchedTimeSlot = new TimeSlot();
            foreach (var TimeSlot in matchedTimeSlotList)
            {

                Console.WriteLine($"开始时间{TimeSlot.StartTime.TimeOfDay.ToString()},当前时间{targetTime.ToString()}");
                if (targetTime >= TimeSlot.StartTime.TimeOfDay && targetTime <= TimeSlot.EndTime.TimeOfDay)
                {
                    matchedTimeSlot.TimeSlotId = TimeSlot.TimeSlotId;
                    Console.WriteLine("已经找到对应的时间戳");
                }
            }
            // 3. 构建结果（若未匹配到时间段，TimeSlotId 保持空字符串）
            return new SemesterWeekInfo
            {
                Year = year.ToString(),
                Semester = semester.ToString(),
                WeekIndex = weekIndex,
                TimeSlotId = matchedTimeSlot?.TimeSlotId ?? string.Empty
            };
        }
        private string GetWeekColumnValue(Class_Time ct, int weekIndex)
        {
            return weekIndex switch
            {
                1 => ct.Week1,
                2 => ct.Week2,
                3 => ct.Week3,
                4 => ct.Week4,
                5 => ct.Week5,
                6 => ct.Week6,
                7 => ct.Week7,
                8 => ct.Week8,
                9 => ct.Week9,
                10 => ct.Week10,
                11 => ct.Week11,
                12 => ct.Week12,
                13 => ct.Week13,
                14 => ct.Week14,
                15 => ct.Week15,
                16 => ct.Week16,
                17 => ct.Week17,
                18 => ct.Week18,
                19 => ct.Week19,
                20 => ct.Week20,
                21 => ct.Week21,
                22 => ct.Week22,
                _ => string.Empty
            };
        }

        public async Task<List<ClassroomUsageRes>> GetCampusListAsync()
        {
            try
            {
                var campuses = await _db.Queryable<Campus>()
                    .Select(c => new ClassroomUsageRes
                    {
                        ClassroomId = c.CId,
                        RoomNumber = "",
                        BuildingName = "",
                        CampusName = c.Name,
                        Capacity = 0,
                        Type = "",
                        IsOccupied = false
                    })
                    .ToListAsync();

                return campuses;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取校区列表失败: {ex.Message}");
                throw new Exception($"获取校区列表失败: {ex.Message}");
            }
        }

        public async Task<List<ClassroomUsageRes>> GetBuildingListAsync(string campusId)
        {
            try
            {
                Console.WriteLine($"开始获取教学楼列表，校区ID: '{campusId}'");
                Console.WriteLine($"校区ID长度: {campusId?.Length}");

                // 先查询所有教学楼，看看数据结构
                var allBuildings = await _db.Queryable<Building>().ToListAsync();
                Console.WriteLine($"数据库中总共有 {allBuildings.Count} 个教学楼");

                if (allBuildings.Count > 0)
                {
                    Console.WriteLine("前3个教学楼数据:");
                    for (int i = 0; i < Math.Min(3, allBuildings.Count); i++)
                    {
                        var b = allBuildings[i];
                        Console.WriteLine($"  教学楼{i + 1}: BuildingId='{b.BuildingId}', CampusId='{b.CId}', BuildingName='{b.Name}'");
                    }
                }

                var buildings = await _db.Queryable<Building>()
                    .Where(b => b.CId.Trim() == campusId.Trim())
                    .Select(b => new ClassroomUsageRes
                    {
                        ClassroomId = b.BuildingId.Trim(),
                        RoomNumber = "",
                        BuildingName = b.Name.Trim(),
                        CampusName = "",
                        Capacity = 0,
                        Type = "",
                        IsOccupied = false
                    })
                    .ToListAsync();

                Console.WriteLine($"查询到 {buildings.Count} 个匹配的教学楼");
                return buildings;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取教学楼列表失败: {ex.Message}");
                throw new Exception($"获取教学楼列表失败: {ex.Message}");
            }
        }

        public async Task<List<ClassroomUsageRes>> GetTimeSlotListAsync()
        {
            try
            {
                var timeSlots = await _db.Queryable<TimeSlot>()
                    .Select(ts => new ClassroomUsageRes
                    {
                        ClassroomId = ts.TimeSlotId,
                        RoomNumber = $"{ts.StartTime:HH:mm}-{ts.EndTime:HH:mm}",
                        BuildingName = "",
                        CampusName = "",
                        Capacity = 0,
                        Type = "",
                        IsOccupied = false
                    })
                    .ToListAsync();

                return timeSlots;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取时间段列表失败: {ex.Message}");
                throw new Exception($"获取时间段列表失败: {ex.Message}");
            }
        }

        public async Task<ClassroomUsageRes?> GetClassroomInfoAsync(string classroomId)
        {
            try
            {
                var classroom = await _db.Queryable<Classroom, Building, Campus>(
                    (c, b, campus) => new object[]
                    {
                        JoinType.Left, c.BuildingId == b.BuildingId,
                        JoinType.Left, b.CId == campus.CId
                    })
                    .Where((c, b, campus) => c.ClassroomId == classroomId)
                    .Select((c, b, campus) => new ClassroomUsageRes
                    {
                        ClassroomId = c.ClassroomId,
                        RoomNumber = c.RoomNumber,
                        BuildingName = b.Name ?? "",
                        CampusName = campus.Name ?? "",
                        Capacity = c.Capacity,
                        Type = c.Type,
                        IsOccupied = false
                    })
                    .FirstAsync();

                return classroom;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取教室信息失败: {ex.Message}");
                return null;
            }
        }
    }
}