using Interface;
using Microsoft.Extensions.Logging;
using Model.Dto.Invigilate;
using Model.Entitys;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Service
{
    public class InvigilateService : IInvigilateService
    {
        private readonly ISqlSugarClient _db;
        private readonly ILogger<InvigilateService> _logger;

        public InvigilateService(ISqlSugarClient db, ILogger<InvigilateService> logger)
        {
            _db = db;
            _logger = logger;
        }

        // 获取指定教师的监考列表
        public async Task<List<InvigilateDto>> GetInvigilateList(string teacherId)
        {
            try
            {
                // 关联 教师监考表、考试表、课程表、教室表、教学楼表、时间段表，获取一场监考的全部信息
                var examInfos = await _db.Queryable<TeacherExam>()
                    .InnerJoin<Exams>((te, ex) => te.ExamId.Trim() == ex.ExamId.Trim())
                    .LeftJoin<Course>((te, ex, co) => ex.CourseId.Trim() == co.CourseId.Trim())
                    .LeftJoin<Classroom>((te, ex, co, cr) => ex.ClassroomId.Trim() == cr.ClassroomId.Trim())
                    .LeftJoin<Building>((te, ex, co, cr, bu) => cr.BuildingId.Trim() == bu.BuildingId.Trim())
                    .LeftJoin<TimeSlot>((te, ex, co, cr, bu, ts) => ex.TimeSlotId.Trim() == ts.TimeSlotId.Trim())
                    .Where(te => te.TeacherId.Trim() == teacherId)
                    .Select((te, ex, co, cr, bu, ts) => new InvigilateDto
                    {
                        CourseId = ex.CourseId,
                        Semester = ex.Semester,
                        Year = ex.Year,
                        CourseName = co.Name,
                        ExamTime = ts.StartTime,
                        ExamLocation = bu.Name.Trim() + " " + cr.RoomNumber.Trim(),
                        StudentCount = 0
                    })
                    .ToListAsync();

                foreach (var info in examInfos)
                {
                    info.StudentCount = await _db.Queryable<Takes>()
                        .Where(t => t.CourseId.Trim() == info.CourseId.Trim() && t.Semester == info.Semester && t.Year == info.Year)
                        .CountAsync();
                }

                _logger.LogInformation("为教师 {TeacherId} 查询到 {Count} 条监考记录", teacherId, examInfos.Count);
                return examInfos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取教师 {TeacherId} 的监考列表时发生异常", teacherId);
                return new List<InvigilateDto>(); // 出错时返回空列表，防止程序崩溃
            }
        }

        // 生成随机座位表
        public async Task<SeatArrangementDto> GenerateSeatArrangement(SeatArrangementRequest req)
        {
            _logger.LogInformation("开始为课程 {CourseId} (学期: {Semester}, 学年: {Year}) 进行排座", req.CourseId, req.Semester, req.Year);

            try
            {
                // 根据课程、学期、学年，从选课表里找到所有要参加考试的学生ID
                var studentIds = await _db.Queryable<Takes>()
                    .Where(t => t.CourseId.Trim() == req.CourseId.Trim() && t.Semester == req.Semester && t.Year == req.Year)
                    .Select(t => t.StudentId.Trim())
                    .ToListAsync();

                if (studentIds == null || !studentIds.Any())
                {
                    _logger.LogWarning("未找到参加该场考试的学生，无法排座。");
                    return new SeatArrangementDto();
                }

                // 根据学生ID列表，查询这些学生的学号和姓名
                var students = await _db.Queryable<Student>()
                    .Where(s => studentIds.Contains(s.Id.Trim()))
                    .Select(s => new StudentSeatInfo { StudentId = s.Id, StudentName = s.Name })
                    .ToListAsync();

                if (students.Count > (req.Rows * req.Cols))// 检查：如果学生人数大于教室容量，则无法排座
                {
                    _logger.LogWarning("排座失败：学生总数 {StudentCount} 大于教室容量 {Capacity}", students.Count, req.Rows * req.Cols);
                    return new SeatArrangementDto();
                }

                //核心算法：Fisher-Yates洗牌算法，随机打乱学生列表顺序
                var random = new Random();
                var shuffledStudents = new List<StudentSeatInfo>(students); // 创建一个副本进行操作
                int n = shuffledStudents.Count;
                while (n > 1)
                {
                    n--;
                    int k = random.Next(n + 1);
                    // 交换位置
                    var value = shuffledStudents[k];
                    shuffledStudents[k] = shuffledStudents[n];
                    shuffledStudents[n] = value;
                }

                // 生成座位表，填入被打乱后的学生
                var seatingPlan = new List<List<StudentSeatInfo?>>();
                int studentIndex = 0;
                for (int i = 0; i < req.Rows; i++)
                {
                    var row = new List<StudentSeatInfo?>();
                    for (int j = 0; j < req.Cols; j++)
                    {
                        if (studentIndex < shuffledStudents.Count)
                        {
                            row.Add(shuffledStudents[studentIndex++]);
                        }
                        else
                        {
                            row.Add(null);
                        }
                    }
                    seatingPlan.Add(row);
                }

                var result = new SeatArrangementDto { SeatingPlan = seatingPlan };
                _logger.LogInformation("排座成功，共处理 {Count} 名学生", students.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "排座时发生错误");
                return new SeatArrangementDto();
            }
        }
    }
}