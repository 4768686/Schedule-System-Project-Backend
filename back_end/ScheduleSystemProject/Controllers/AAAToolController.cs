using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model.Entitys;
using SqlSugar;
using System.Reflection;
using Service;
using System.IO;
using Model.Dto.Relation;
using Microsoft.AspNetCore.DataProtection.KeyManagement.Internal;
using Microsoft.AspNetCore.Server.IIS;
using Dm.util;
using AutoMapper.Configuration.Conventions; 

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class AAAToolController : BaseController
    {
        private readonly ISqlSugarClient _db;
        private static readonly Random _random = new Random();//随机数
        private enum UserType { ADM1=0,ADM2=1,Teacher = 2, Student = 3 };
        public AAAToolController(ISqlSugarClient db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<bool> CodeFirst()
        {
            // 1. 反射加载实体类所在程序集
            string nspace = "Model.Entitys";
            Assembly modelAssembly = Assembly.LoadFrom(AppContext.BaseDirectory + "Model.dll");
            Type[] entityTypes = modelAssembly.GetTypes()
                .Where(p => p.Namespace == nspace)
                .ToArray();

            // 2. 仅创建不存在的表（避免修改已有表结构）
            foreach (var type in entityTypes)
            {
                // 检查表是否存在
                bool tableExists = _db.DbMaintenance.IsAnyTable(type.Name);
                if (!tableExists)
                {
                    // 表不存在时创建（此时表为空，可正常添加非空列）
                    _db.CodeFirst.SetStringDefaultLength(200).InitTables(type);
                }
            }

            // 3. 准备初始化用户数据
            var defaultPassword = "123456";
            var usersToCreate = new List<Users>
            {
                new Users { Id = "S202301", Name = "张明", NickName = "小明", UserType = 3 ,Email="neutron2463@163.com"},
                new Users { Id = "S202302", Name = "李华", NickName = "小李", UserType = 3 ,Email="neutron2463@163.com"},
                new Users { Id = "S202303", Name = "王芳", NickName = "小芳", UserType = 3 ,Email="neutron2463@163.com"},
                new Users { Id = "S202304", Name = "赵勇", NickName = "小赵", UserType = 3 ,Email="neutron2463@163.com"},
                new Users { Id = "S202305", Name = "陈婷", NickName = "婷婷", UserType = 3 , Email = "neutron2463@163.com"},
                new Users { Id = "T001", Name = "王教授", NickName = "王老师", UserType = 2 ,Email="neutron2463@163.com"},
                new Users { Id = "T002", Name = "李教授", NickName = "李老师", UserType = 2 ,Email="neutron2463@163.com"},
                new Users { Id = "T003", Name = "张教授", NickName = "张老师", UserType = 2 , Email = "neutron2463@163.com"},
                new Users { Id = "T004", Name = "刘教授", NickName = "刘老师", UserType = 2 , Email = "neutron2463@163.com"},
                new Users { Id = "T005", Name = "陈教授", NickName = "陈老师", UserType = 2 , Email = "neutron2463@163.com"},
                new Users { Id = "T006", Name = "杨教授", NickName = "杨老师", UserType = 2 ,Email="neutron2463@163.com"},
                new Users { Id = "ADM001", Name = "管理员1", NickName = "系统管理员", UserType = 0 ,Email="neutron2463@163.com"},
                new Users { Id = "ADM002", Name = "教务处", NickName = "教务管理员", UserType = 1 ,Email="neutron2463@163.com"},
                new Users { Id = "ADM003", Name = "学生处", NickName = "学生管理员", UserType = 1 ,Email="neutron2463@163.com"},
                new Users { Id = "ADM004", Name = "后勤处", NickName = "后勤管理", UserType = 1 ,Email="neutron2463@163.com"},
                new Users { Id = "2350942", Name = "千早爱音", NickName = "教师", UserType = 2 ,Email="neutron2463@163.com"},
                new Users { Id = "2350943", Name = "长崎素世", NickName = "学生", UserType = 3 ,Email="neutron2463@163.com"}
            };

            // 4. 为用户生成盐值和哈希密码
            foreach (var user in usersToCreate)
            {
                string salt = PasswordHelper.GenerateSalt();
                string hash = PasswordHelper.HashPassword(defaultPassword, salt);
                user.Salt = salt;
                user.PasswordHash = hash;
            }

            // 5. 筛选出表中不存在的用户（避免重复插入）
            var existingUserIds = await _db.Queryable<Users>()
                .Where(u => usersToCreate.Select(x => x.Id).Contains(u.Id))
                .Select(u => u.Id)
                .ToListAsync();
            var usersToInsert = usersToCreate
                .Where(u => !existingUserIds.Contains(u.Id))
                .ToList();

            // 6. 批量插入新用户（表非空时也能正常执行）
            if (usersToInsert.Any())
            {
                var result = await _db.Insertable(usersToInsert).ExecuteCommandAsync();
                return result > 0;
            }

            // 所有用户已存在，返回成功
            return true;
        }

        [HttpGet]
        /// <summary>
        /// 主函数：协调学生选课数据的初始化（用户、课程、班级）
        /// </summary>
        public async Task<bool> StudentSelectCourseData()
        {
            try
            {
                // 分步执行数据初始化
                //初始化学生和用户
                //await InitializeUsers();
                ////添加课程和课程班
                //await InitializeCoursesAndClasses();
                ////将课程班添加到选课中
                //await InitializeSelection();
                ////初始化时间戳，并为每个课程添加时间戳
                //await InitializeTime();
                ////初始化校区，教学楼，
                //await InitializeBuilding();
                ////初始化竞赛信息
                //await InitializeContest();
                ////初始化课程班教室信息
                //await InitializeClassClassroom();
                ////初始化考试相关信息
                //await InitializeExam();
                ////初始化教师教课和教师监考
                //await InitializeTeacherRelations();
                //初始化上课记录
                //await InitializeTakes();
                //初始化导师关系记录
                await InitializeIS();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"StudentSelectCourseData 执行失败: {ex.Message}");
                Console.WriteLine($"堆栈跟踪: {ex.StackTrace}");
                throw;
            }
        }

        /// <summary>
        /// 初始化学生用户数据，Users,Student
        /// </summary>
        /// <summary>
        /// 初始化学生和教师用户数据（同步生成Users表、Student表、TEACHER表数据）
        /// </summary>

        private async Task InitializeUsers()
        {
            // ========================= 1. 基础配置与常量定义 =========================
            // 通用配置
            const string defaultPassword = "123456"; // 测试环境默认密码，生产环境需加密存储
            const bool shouldDeleteAll = false;      // 是否清理现有数据（谨慎启用）
            var currentYear = DateTime.Now.Year;     // 当前年份（用于计算教龄）

            // 学生配置
            const int studentCount = 200;            // 生成学生数量
            const string studentMajorId = "MAJ001";  // 学生所属专业ID
            const int studentStartYear = 2023;       // 学生入学年份
            const int studentEndYear = 2027;         // 学生毕业年份
            const string studentTelephone = "19997738257"; // 学生测试电话
            const decimal studentGpa = 0;         // 学生初始GPA
            const int studentAttemptedCredit = 0;   // 已修学分（尝试）
            const int studentEarnedCredit = 0;      // 已获学分
            const string studentSex = "男";          // 学生测试性别

            // 教师配置（严格匹配TEACHER表字段）
            const int teacherCount = 20;             // 生成教师数量
            const string teacherMajorId = "MAJ001";  // 教师所属专业ID（外键关联专业表）
            const int teacherMinStartYear = 2005;    // 教师最小入职年份（避免教龄为负）
            const string teacherDefaultTelephone = "13800138000"; // 教师测试电话
            const string teacherDefaultSex = "男";   // 教师测试性别
            const string teacherDefaultLevel = "讲师";// 教师默认职称（对应TEACHER表LEVEL字段）
            const string teacherDefaultInfo = "系统初始化生成的教师数据"; // 附加信息




            // ========================= 2. 数据清理（可选） =========================
            if (shouldDeleteAll)
            {
                // 按依赖顺序删除：先删子表（Student/Teacher），再删主表（Users）
                var studentDeleteCount = await _db.Deleteable<Student>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 Student 表 {studentDeleteCount} 条记录");

                var teacherDeleteCount = await _db.Deleteable<Teacher>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 TEACHER 表 {teacherDeleteCount} 条记录");

                var userDeleteCount = await _db.Deleteable<Users>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 Users 表 {userDeleteCount} 条记录");
            }


            // ========================= 3. 生成Users表数据（含学生+教师） =========================
            var usersToCreate = new List<Users>();
            //生成管理员信息
            
            usersToCreate.Add(new Users
            {
                Id = "ADM001",
                Name = "一级管理员", 
                NickName = "一级管理员",  
                UserType = (int)UserType.ADM1,
                Email = "ADM001@school.com", // 唯一邮箱：student001@school.com
                Salt = string.Empty, // 暂存空值，后续统一生成哈希
                PasswordHash = string.Empty
            });
            usersToCreate.Add(new Users
            {
                Id = "ADM002",
                Name = "二级管理员",
                NickName = "二级管理员",
                UserType = (int)UserType.ADM2,
                Email = "ADM002@school.com", // 唯一邮箱：student001@school.com
                Salt = string.Empty, // 暂存空值，后续统一生成哈希
                PasswordHash = string.Empty
            });
            // 3.1 生成学生用户
            for (int i = 0; i < studentCount; i++)
            {
                // 学生ID格式：S2023XXX（如S2023001、S2023010、S2023100）
                string studentId = i switch
                {
                    < 10 => $"S202300{i}",
                    < 100 => $"S20230{i}",
                    _ => $"S2023{i}"
                };

                usersToCreate.Add(new Users
                {
                    Id = studentId,
                    Name = $"Student{i.ToString().PadLeft(3, '0')}", // 姓名：Student001
                    NickName = $"学生{i.ToString().PadLeft(3, '0')}",  // 昵称：学生001
                    UserType = (int)UserType.Student,
                    Email = $"student{i.ToString().PadLeft(3, '0')}@school.com", // 唯一邮箱：student001@school.com
                    Salt = string.Empty, // 暂存空值，后续统一生成哈希
                    PasswordHash = string.Empty
                });
            }

            // 3.2 生成教师用户（匹配TEACHER表主键TEACHER_ID）
            for (int i = 0; i < teacherCount; i++)
            {
                // 教师ID格式：T2023XXX（与学生ID区分，如T2023001）
                string teacherId = i switch
                {
                    < 10 => $"T202300{i}",
                    < 100 => $"T20230{i}",
                    _ => $"T2023{i}"
                };

                // 随机生成入职年份（2005-当前年），避免教龄计算异常

                int teacherStartYear = _random.Next(teacherMinStartYear, currentYear + 1);

                usersToCreate.Add(new Users
                {
                    Id = teacherId, // 与TEACHER表TEACHER_ID保持一致
                    Name = $"Teacher{i.ToString().PadLeft(2, '0')}", // 姓名：Teacher01
                    NickName = $"教师{i.ToString().PadLeft(2, '0')}",  // 昵称：教师01
                    UserType = (int)UserType.Teacher,
                    Email = $"teacher{i.ToString().PadLeft(2, '0')}@school.com", // 唯一邮箱：teacher01@school.com
                    Salt = string.Empty,
                    PasswordHash = string.Empty
                });
            }

            // 3.3 统一生成密码哈希（所有用户共用默认密码，生产环境需修改）
            foreach (var user in usersToCreate)
            {
                string salt = PasswordHelper.GenerateSalt();
                user.Salt = salt;
                user.PasswordHash = PasswordHelper.HashPassword(defaultPassword, salt);
            }


            // ========================= 4. 生成Student表数据 =========================
            var studentsToCreate = usersToCreate
                .Where(u => u.UserType == (int)UserType.Student)
                .Select(user => new Student
                {
                    Id = user.Id,
                    Name = user.Name,
                    MajorId = studentMajorId,
                    StartYear = studentStartYear,
                    EndYear = studentEndYear,
                    Telephone = studentTelephone,
                    Email = user.Email,
                    Gpa = studentGpa,
                    AttemptedCredit = studentAttemptedCredit,
                    EarnedCredit = studentEarnedCredit,
                    Sex = studentSex
                })
                .ToList();


            // ========================= 5. 生成TEACHER表数据（严格匹配实体类字段） =========================
            var teachersToCreate = usersToCreate
                .Where(u => u.UserType == (int)UserType.Teacher)
                .Select(user =>
                {
                    // 提取用户ID中的序号（如T2023001 → 001 → 1），用于计算入职年份
                    int teacherSeq = int.Parse(user.Id.Replace("T2023", ""));
                    var random = new Random(teacherSeq); // 固定种子，确保每次生成结果一致
                    int startYear = random.Next(teacherMinStartYear, currentYear + 1);

                    return new Teacher
                    {
                        // 核心字段：与TEACHER表一一对应
                        TeacherId = user.Id,                  // 主键（与Users表Id一致）
                        TeacherName = user.Name,              // 教师姓名（非空）
                        MajorId = teacherMajorId,             // 所属专业ID（外键）
                        StartYear = startYear,                // 入职年份
                        WorkYear = currentYear - startYear,   // 教龄（当前年 - 入职年）
                        Telephone = $"{teacherDefaultTelephone.Substring(0, 10)}{teacherSeq}", // 差异化电话：13800138001、13800138002
                        Email = user.Email,                   // 邮箱（与Users表一致）
                        Information = teacherDefaultInfo,     // 附加信息
                        Sex = teacherDefaultSex,
                        Level = teacherDefaultLevel
                    };
                })
                .ToList();


            // ========================= 6. 数据插入（仅新增不存在的记录） =========================
            // 6.1 插入Users表
            var existingUserIds = await _db.Queryable<Users>()
                .Where(u => usersToCreate.Select(x => x.Id).Contains(u.Id))
                .Select(u => u.Id)
                .ToListAsync();
            var usersToInsert = usersToCreate.Where(u => !existingUserIds.Contains(u.Id)).ToList();

            if (usersToInsert.Any())
            {
                int userInsertCount = await _db.Insertable(usersToInsert).ExecuteCommandAsync();
                Console.WriteLine($"成功插入 Users 表 {userInsertCount} 条记录");
            }
            else
            {
                Console.WriteLine("Users 表所有待生成记录已存在，无需插入");
            }

            // 6.2 插入Student表
            var existingStudentIds = await _db.Queryable<Student>()
                .Where(s => studentsToCreate.Select(x => x.Id).Contains(s.Id))
                .Select(s => s.Id)
                .ToListAsync();
            var studentsToInsert = studentsToCreate.Where(s => !existingStudentIds.Contains(s.Id)).ToList();

            if (studentsToInsert.Any())
            {
                int studentInsertCount = await _db.Insertable(studentsToInsert).ExecuteCommandAsync();
                Console.WriteLine($"成功插入 Student 表 {studentInsertCount} 条记录");
            }
            else
            {
                Console.WriteLine("Student 表所有待生成记录已存在，无需插入");
            }

            // 6.3 插入TEACHER表（核心：匹配Oracle表结构）
            var existingTeacherIds = await _db.Queryable<Teacher>()
                .Where(t => teachersToCreate.Select(x => x.TeacherId).Contains(t.TeacherId)) // 用TeacherId（主键）匹配
                .Select(t => t.TeacherId)
                .ToListAsync();
            var teachersToInsert = teachersToCreate.Where(t => !existingTeacherIds.Contains(t.TeacherId)).ToList();

            if (teachersToInsert.Any())
            {
                int teacherInsertCount = await _db.Insertable(teachersToInsert).ExecuteCommandAsync();
                Console.WriteLine($"成功插入 TEACHER 表 {teacherInsertCount} 条记录");
            }
            else
            {
                Console.WriteLine("TEACHER 表所有待生成记录已存在，无需插入");
            }
        }

        /// <summary>
        /// 初始化课程和班级数据,Course,Class
        /// </summary>
        private async Task InitializeCoursesAndClasses()
        {
            // 配置参数 - 集中管理便于调整
            const int courseTotal = 30;               // 课程总数
            const int classesPerCourse = 5;           // 每门课程的班级数量
            const int classCapacity = 45;             // 班级容量
            const int courseCredits = 5;              // 课程学分
            const int courseBeginWeek = 1;            // 课程开始周
            const int courseEndWeek = 17;             // 课程结束周
            const string currentSemester = "0";       // 当前学期 (0表示第一学期)
            const string currentYear = "2025";        // 当前学年
            const bool clearExistingData = true;     // 是否清除现有数据开关

            // 初始化待创建列表
            var coursesToCreate = new List<Course>();
            var classesToCreate = new List<Class>();

            // 清除现有数据 (先删课程班，再删课程，避免外键约束)
            if (clearExistingData)
            {
                var classDeleteCount = await _db.Deleteable<Class>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {classDeleteCount} 条课程班记录");

                var courseDeleteCount = await _db.Deleteable<Course>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {courseDeleteCount} 条课程记录");
            }

            // 生成课程数据
            var courseNames = new List<string>
    {
        "高等数学", "线性代数", "大学物理", "计算机基础", "程序设计",
        "数据结构", "操作系统", "计算机网络", "数据库原理", "人工智能",
        "马克思主义原理", "大学英语", "概率论与数理统计", "电路原理", "数字逻辑",
        "信号与系统", "通信原理", "软件工程", "算法分析", "编译原理",
        "计算机组成原理", "微型计算机技术", "嵌入式系统", "机器学习", "深度学习",
        "模式识别", "数字图像处理", "自然语言处理", "计算机图形学", "物联网技术"
    };

            // 生成课程和对应的课程班
            for (int i = 0; i < courseTotal; i++)
            {
                // 生成规范化的课程ID (确保3位数字，如C001, C030)
                string courseId = $"C{i.ToString("D3")}";

                // 添加课程信息
                coursesToCreate.Add(new Course
                {
                    CourseId = courseId,
                    Name = courseNames[i],  // 使用真实课程名称而非数字
                    IsSelect = "Y",         // 允许选课
                    IsExam = "N",           // 暂不设考试
                    Credits = courseCredits,
                    CourseBeginWeek = courseBeginWeek,
                    CourseEndWeek = courseEndWeek
                });

                // 为当前课程生成多个班级
                for (int j = 0; j < classesPerCourse; j++)
                {
                    string classId = $"CLS{i.ToString("D3")}{j.ToString("D2")}";  // 班级ID格式规范化

                    classesToCreate.Add(new Class
                    {
                        CourseId = courseId,
                        ClassId = classId,
                        Name = $"{courseNames[i]}-{j + 1}班",  // 班级名称更具可读性
                        Semester = currentSemester,
                        Year = currentYear,
                        Capacity = classCapacity
                    });
                }
            }

            // 插入课程数据 (去重处理)
            if (coursesToCreate.Any())
            {
                var existingCourseIds = await _db.Queryable<Course>()
                    .Where(c => coursesToCreate.Select(x => x.CourseId).Contains(c.CourseId))
                    .Select(c => c.CourseId)
                    .ToListAsync();

                var coursesToInsert = coursesToCreate
                    .Where(c => !existingCourseIds.Contains(c.CourseId))
                    .ToList();

                if (coursesToInsert.Any())
                {
                    var insertCount = await _db.Insertable(coursesToInsert).ExecuteCommandAsync();
                    Console.WriteLine($"成功插入 {insertCount} 条新课程记录");
                }
                else
                {
                    Console.WriteLine("所有课程记录已存在，无需插入");
                }
            }

            // 插入课程班数据 (去重处理)
            if (classesToCreate.Any())
            {
                var existingClasses = await _db.Queryable<Class>()
                    .Select(c => new { c.CourseId, c.ClassId })
                    .ToListAsync();

                var classesToInsert = classesToCreate
                    .Where(c => !existingClasses.Any(ec =>
                        ec.CourseId == c.CourseId && ec.ClassId == c.ClassId))
                    .ToList();

                if (classesToInsert.Any())
                {
                    try
                    {
                        // 尝试批量插入
                        var batchInsertCount = await _db.Insertable(classesToInsert).ExecuteCommandAsync();
                        Console.WriteLine($"成功批量插入 {batchInsertCount} 条课程班记录");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"批量插入失败: {ex.Message}，将尝试逐条插入");

                        int successCount = 0;
                        var conflictRecords = new List<string>();

                        foreach (var classItem in classesToInsert)
                        {
                            try
                            {
                                var singleInsertCount = await _db.Insertable(classItem).ExecuteCommandAsync();
                                successCount += singleInsertCount;
                            }
                            catch (Exception singleEx)
                            {
                                string conflictInfo = $"课程[{classItem.CourseId}] 班级[{classItem.ClassId}]";
                                conflictRecords.Add($"{conflictInfo} - 错误: {singleEx.Message}");
                            }
                        }

                        Console.WriteLine($"逐条插入完成: 成功 {successCount} 条，失败 {conflictRecords.Count} 条");

                        if (conflictRecords.Any())
                        {
                            Console.WriteLine("冲突详情:");
                            conflictRecords.ForEach(Console.WriteLine);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("所有课程班记录已存在，无需插入");
                }
            }
        }

        /// <summary>
        /// 初始化选课数据,SelectionCourse
        /// </summary>
        private async Task InitializeSelection()
        {
            // 1. 定义删除开关（控制是否清空历史数据，便于重新初始化）
            const bool DeleteSelection = false;       // 选课时间段主表删除开关
            const bool DeleteSelectionCourse = false; // 选课-课程关联表删除开关
            const bool DeleteSelectionMajor = false;  // 选课-专业关联表删除开关

            // 2. 执行删除操作（按开关控制，删除前需确保外键约束允许，或先删关联表再删主表）
            // 注意：关联表需先删除（避免外键引用主表数据导致删除失败）
            if (DeleteSelectionCourse)
            {
                var scDeleteResult = await _db.Deleteable<SelectionCourse>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {scDeleteResult} 条选课-课程关联记录");
            }
            if (DeleteSelectionMajor)
            {
                var smDeleteResult = await _db.Deleteable<SelectionMajor>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {smDeleteResult} 条选课-专业关联记录");
            }
            if (DeleteSelection)
            {
                var sDeleteResult = await _db.Deleteable<Selection>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {sDeleteResult} 条选课时间段记录");
            }

            // 3. 初始化待创建列表（三个表分别对应）
            var selectionToCreate = new List<Selection>();
            var selectionCourseToCreate = new List<SelectionCourse>();
            var selectionMajorToCreate = new List<SelectionMajor>();

            // 4. 配置生成参数（可根据需求调整，贴合选课系统业务场景）
            const int SelectionSum = 4;                // 选课时间段总数（如：2个学年×2个学期=4个时间段）
            const int Year = 2025;                     // 学年（与其他表保持一致）
            var semesters = new[] { 0, 1 };            // 学期：0=第一学期，1=第二学期（数据库注释定义）
            var selectionTypes = new[] { 0, 1 };       // 处理类型：0=随机踢人，1=选满为止（数据库注释定义）
            const int DurationDays = 7;                // 每个选课时间段持续7天
            const int CoursesPerSelection = 8;         // 每个选课时间段关联8门课程
            const int MajorsPerSelection = 5;          // 每个选课时间段关联5个专业

            // 5. 第一步：生成 Selection（选课时间段主表）数据
            var usedSelectionIds = new HashSet<string>(); // 确保选课时间段ID唯一
            var currentDate = DateTime.Now;              // 基准时间（从当前时间开始生成）

            for (int i = 0; i < SelectionSum; i++)
            {
                // 5.1 生成唯一的选课时间段ID（格式：SEL001~SEL004，补0为3位，符合数据库VARCHAR2(10)长度）
                string selectionId;
                do
                {
                    selectionId = $"SEL{i.ToString("D3")}"; // 示例：SEL001、SEL002
                } while (!usedSelectionIds.Add(selectionId)); // HashSet.Add失败则重试（确保唯一）

                // 5.2 生成合理的时间范围（满足数据库约束：END_TIME > BEGIN_TIME）
                var beginTime = currentDate.AddDays(i * (DurationDays + 3)); // 每个时间段间隔3天（避免重叠）
                var endTime = beginTime.AddDays(DurationDays);              // 结束时间比开始时间晚7天

                // 5.3 随机选择学期和处理类型
                int randomSemester = semesters[_random.Next(semesters.Length)];
                int randomType = selectionTypes[_random.Next(selectionTypes.Length)];

                // 5.4 生成选课说明（贴合业务场景，便于识别）
                string info = $"【{Year}学年{(randomSemester == 0 ? "第一" : "第二")}学期选课时间段】" +
                              $"处理规则：{(randomType == 0 ? "人数超限随机踢人" : "选满为止")}，" +
                              $"时间范围：{beginTime:yyyy-MM-dd HH:mm} ~ {endTime:yyyy-MM-dd HH:mm}";

                // 5.5 添加到待创建列表（严格匹配数据库表结构和实体类属性）
                selectionToCreate.Add(new Selection
                {
                    SelectionId = selectionId,
                    BeginTime = beginTime,
                    EndTime = endTime,
                    Information = info,
                    Type = randomType,          // 补充实体类缺失的Type属性（数据库表有该字段，需确保实体类已同步）
                    Semester = randomSemester,  // 补充实体类缺失的Semester属性（同上）
                    Year = Year                 // 补充实体类缺失的Year属性（同上，默认2025）
                });
            }

            // 6. 第二步：去重插入 Selection 数据（主表数据需先插入，关联表依赖其SelectionId）
            var existingSelection = await _db.Queryable<Selection>()
                .Select(s => new { s.SelectionId }) // 按主键SelectionId去重
                .ToListAsync();

            var selectionToInsert = selectionToCreate
                .Where(newS => !existingSelection.Any(existing => existing.SelectionId == newS.SelectionId))
                .ToList();

            if (selectionToInsert.Any())
            {
                var sResult = await _db.Insertable(selectionToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {sResult} 条选课时间段记录");
            }
            else
            {
                Console.WriteLine("所有选课时间段信息已存在，无需插入");
            }

            // 7. 第三步：生成 SelectionCourse（选课-课程关联表）数据
            // 7.1 先查询数据库中已存在的有效课程ID（确保外键关联真实课程）
            var validCourseIds = await _db.Queryable<Course>()
                .Select(c => c.CourseId)
                .Distinct()
                .ToArrayAsync();

            if (validCourseIds.Length == 0)
            {
                Console.WriteLine("数据库中无有效课程数据，无法生成选课-课程关联记录");
            }
            else
            {
                // 7.2 获取已插入的选课时间段ID（含历史数据，确保关联有效性）
                var existingSelectionIds = await _db.Queryable<Selection>()
                    .Select(s => s.SelectionId)
                    .Distinct()
                    .ToArrayAsync();

                // 7.3 为每个选课时间段关联指定数量的随机课程（避免重复组合）
                foreach (var selectionId in existingSelectionIds)
                {
                    // 随机选择 CoursesPerSelection 门不重复的课程
                    var selectedCourses = validCourseIds
                        .OrderBy(_ => _random.Next()) // 随机排序
                        .Take(CoursesPerSelection)   // 取前N门
                        .ToList();

                    // 生成关联记录
                    foreach (var courseId in selectedCourses)
                    {
                        selectionCourseToCreate.Add(new SelectionCourse
                        {
                            SelectionId = selectionId,
                            CourseId = courseId
                        });
                    }
                }

                // 7.4 去重插入 SelectionCourse（按 SelectionId+CourseId 复合主键去重）
                var existingSc = await _db.Queryable<SelectionCourse>()
                    .Select(sc => new { sc.SelectionId, sc.CourseId }) // 复合唯一键
                    .ToListAsync();

                var scToInsert = selectionCourseToCreate
                    .Where(newSc => !existingSc.Any(existing =>
                        existing.SelectionId == newSc.SelectionId && existing.CourseId == newSc.CourseId
                    ))
                    .ToList();

                if (scToInsert.Any())
                {
                    var scResult = await _db.Insertable(scToInsert).ExecuteCommandAsync();
                    Console.WriteLine($"插入了 {scResult} 条选课-课程关联记录");
                }
                else
                {
                    Console.WriteLine("所有选课-课程关联记录已存在，无需插入");
                }
            }

            // 8. 第四步：生成 SelectionMajor（选课-专业关联表）数据
            // 8.1 先查询数据库中已存在的有效专业ID（确保外键关联真实专业）
            var validMajorIds = await _db.Queryable<Major>()
                .Select(m => m.MajorId)
                .Distinct()
                .ToArrayAsync();

            if (validMajorIds.Length == 0)
            {
                Console.WriteLine("数据库中无有效专业数据，无法生成选课-专业关联记录");
            }
            else
            {
                // 8.2 再次获取已插入的选课时间段ID（与关联课程复用逻辑，确保一致性）
                var existingSelectionIds = await _db.Queryable<Selection>()
                    .Select(s => s.SelectionId)
                    .Distinct()
                    .ToArrayAsync();

                // 8.3 为每个选课时间段关联指定数量的随机专业（避免重复组合）
                foreach (var selectionId in existingSelectionIds)
                {
                    // 随机选择 MajorsPerSelection 个不重复的专业
                    var selectedMajors = validMajorIds
                        .OrderBy(_ => _random.Next()) // 随机排序
                        .Take(MajorsPerSelection)    // 取前N个
                        .ToList();

                    // 生成关联记录
                    foreach (var majorId in selectedMajors)
                    {
                        selectionMajorToCreate.Add(new SelectionMajor
                        {
                            SelectionId = selectionId,
                            MajorId = majorId
                        });
                    }
                }

                // 8.4 去重插入 SelectionMajor（按 SelectionId+MajorId 复合主键去重）
                var existingSm = await _db.Queryable<SelectionMajor>()
                    .Select(sm => new { sm.SelectionId, sm.MajorId }) // 复合唯一键
                    .ToListAsync();

                var smToInsert = selectionMajorToCreate
                    .Where(newSm => !existingSm.Any(existing =>
                        existing.SelectionId == newSm.SelectionId && existing.MajorId == newSm.MajorId
                    ))
                    .ToList();

                if (smToInsert.Any())
                {
                    var smResult = await _db.Insertable(smToInsert).ExecuteCommandAsync();
                    Console.WriteLine($"插入了 {smResult} 条选课-专业关联记录");
                }
                else
                {
                    Console.WriteLine("所有选课-专业关联记录已存在，无需插入");
                }
            }
        }
        private async Task InitializeTime()
        {
            // 配置参数 - 集中管理，便于调整
            const bool deleteTimeSlots = true;       // 是否删除现有时间段数据
            const bool deleteClassTimes = false;     // 是否删除现有课程时间数据
            const int daysPerWeek = 7;               // 每周上课天数
            const int slotsPerDay = 12;              // 每天课时数
            const int classDurationMinutes = 45;     // 每节课时长(分钟)
            const int breakDurationMinutes = 10;     // 课间休息时长(分钟)
            const int weeklyClassGroups = 2;         // 每门课每周上课组数(每组2节课)
            const string currentYear = "2025";       // 当前学年
            const string currentSemester = "0";      // 当前学期
            const int totalWeeks = 22;               // 总教学周数(Week1~Week22)

            // 1. 清除现有数据（按依赖顺序删除，避免外键约束问题）
            if (deleteClassTimes || true)
            {
                var classTimeDeleteCount = await _db.Deleteable<Class_Time>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {classTimeDeleteCount} 条课程时间记录");
            }
            if (deleteTimeSlots)
            {
                var timeSlotDeleteCount = await _db.Deleteable<TimeSlot>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {timeSlotDeleteCount} 条时间段记录");  // 修正原"用户记录"的错误描述
            }

            // 2. 生成并插入时间段数据(TimeSlot)
            var timeSlotsToCreate = new List<TimeSlot>();
            var dailyBaseStartTime = new DateTime(2025, 1, 1, 8, 0, 0);  // 每日上课基准时间(仅表示当天时间，无具体日期意义)

            for (int day = 0; day < daysPerWeek; day++)
            {
                for (int slot = 0; slot < slotsPerDay; slot++)
                {
                    // 计算当前课时的开始时间：基准时间 + 前面所有课时的(课时+课间)
                    var startTime = dailyBaseStartTime.AddMinutes(slot * (classDurationMinutes + breakDurationMinutes));
                    // 计算当前课时的结束时间：开始时间 + 课时时长
                    var endTime = startTime.AddMinutes(classDurationMinutes);

                    timeSlotsToCreate.Add(new TimeSlot
                    {
                        Day = day.ToString(),
                        TimeSlotId = (day * slotsPerDay + slot).ToString(),  // 生成唯一ID(0~83)
                        StartTime = startTime,
                        EndTime = endTime
                    });
                }
                Console.WriteLine($"已生成第 {day + 1} 天的 {slotsPerDay} 个时间段");
            }

            // 批量插入时间段（优化原逐条插入逻辑，减少数据库交互）
            if (timeSlotsToCreate.Any())
            {
                var timeSlotInsertCount = await _db.Insertable(timeSlotsToCreate).ExecuteCommandAsync();
                Console.WriteLine($"成功插入 {timeSlotInsertCount} 条时间段记录");
            }

            // 3. 生成并插入课程时间数据(Class_Time)
            // 3.1 获取所有课程班信息(用于关联课程时间)
            var classInfos = await _db.Queryable<Class>()
                .Select(c => new { c.CourseId, c.ClassId })
                .Distinct()
                .ToArrayAsync();

            if (!classInfos.Any())
            {
                Console.WriteLine("未查询到课程班数据，跳过课程时间生成");
                return;
            }

            // 3.2 生成课程时间数据
            var classTimesToCreate = new List<Class_Time>();
            var totalTimeSlots = daysPerWeek * slotsPerDay;  // 总课时数(7*12=84)

            foreach (var classInfo in classInfos)
            {
                var weeklyTimeSlotIds = new List<int>();  // 存储每周上课的时间段ID

                // 生成不重复的上课时间段(每组2节课，共weeklyClassGroups组)
                for (int i = 0; i < weeklyClassGroups; i++)
                {
                    // 确保生成的是偶数ID(保证连续两节课为一组)
                    int randomSlotId;
                    do
                    {
                        randomSlotId = _random.Next(0, totalTimeSlots);
                        randomSlotId = randomSlotId / 2 * 2;  // 转为偶数(0,2,4...)
                    }
                    // 检查当前组及下一节课是否已被占用
                    while (weeklyTimeSlotIds.Contains(randomSlotId) || weeklyTimeSlotIds.Contains(randomSlotId + 1));

                    weeklyTimeSlotIds.Add(randomSlotId);
                    weeklyTimeSlotIds.Add(randomSlotId + 1);
                }

                // 将时间段ID转为字符串(如"0,1,4,5")
                var timeSlotStr = string.Join(",", weeklyTimeSlotIds);

                // 创建课程时间记录(所有教学周使用相同的时间段)
                var classTime = new Class_Time
                {
                    CourseId = classInfo.CourseId,
                    ClassId = classInfo.ClassId,
                    Semester = currentSemester,
                    Year = currentYear
                };

                // 批量赋值所有教学周(避免重复代码)
                for (int week = 1; week <= totalWeeks; week++)
                {
                    var property = typeof(Class_Time).GetProperty($"Week{week}");
                    property?.SetValue(classTime, timeSlotStr);
                }

                classTimesToCreate.Add(classTime);
            }

            // 3.3 去重插入课程时间数据
            var existingClassTimeKeys = await _db.Queryable<Class_Time>()
                .Select(ct => new { ct.CourseId, ct.ClassId })
                .ToListAsync();

            var classTimesToInsert = classTimesToCreate
                .Where(newCt => !existingClassTimeKeys.Any(
                    existing => existing.CourseId == newCt.CourseId
                              && existing.ClassId == newCt.ClassId
                ))
                .ToList();

            if (classTimesToInsert.Any())
            {
                var classTimeInsertCount = await _db.Insertable(classTimesToInsert).ExecuteCommandAsync();
                Console.WriteLine($"成功插入 {classTimeInsertCount} 条课程时间记录");
            }
            else
            {
                Console.WriteLine("所有课程时间信息已存在，无需插入");
            }
        }

        private async Task InitializeBuilding()
        {
            // 1. 定义删除开关（新增Major表删除开关）
            const bool DeleteCampus = false;
            const bool DeleteBuiding = false;
            const bool DeleteClassroom = true;
            const bool DeleteDepartment = false;
            const bool DeleteMajor = false; // 新增：专业表删除开关

            // 2. 执行删除操作（新增Major表删除逻辑）
            if (DeleteCampus)
            {
                var CampusDeleteResult = await _db.Deleteable<Campus>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {CampusDeleteResult} 条校区");
            }
            if (DeleteBuiding)
            {
                var BuildingDeleteResult = await _db.Deleteable<Building>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {BuildingDeleteResult} 条教学楼");
            }
            if (DeleteClassroom)
            {
                var ClassroomDeleteResult = await _db.Deleteable<Classroom>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {ClassroomDeleteResult} 条教室");
            }
            if (DeleteDepartment)
            {
                var DepartmentDeleteResult = await _db.Deleteable<Department>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {DepartmentDeleteResult} 条部门记录");
            }
            // 新增：删除专业表数据
            if (DeleteMajor)
            {
                var MajorDeleteResult = await _db.Deleteable<Major>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {MajorDeleteResult} 条专业记录");
            }

            // 3. 初始化待创建列表（新增MajorToCreate）
            var CampusToCreate = new List<Campus>();
            var BuildingToCreate = new List<Building>();
            var ClassroomToCreate = new List<Classroom>();
            var DepartmentToCreate = new List<Department>();
            var MajorToCreate = new List<Major>(); // 新增：专业待创建列表

            // 4. 基础配置（保持不变）
            const int CampusSum = 3;
            const int BuildingSumOfEachCampus = 10;
            const int FloorSumOfEachBuilding = 5;
            const int RoomSumOfEachfloor = 10;
            const int Capacity = 60;
            const string type = "普通教室";
            int BuildingId = 0;

            // 5. 生成校区、教学楼、教室数据（保持不变）
            for (int i = 0; i < CampusSum; i++)
            {
                CampusToCreate.Add(new Campus
                {
                    CId = "C" + i,
                    Name = "C" + i,
                    Address = "C" + i
                });

                for (int j = 0; j < BuildingSumOfEachCampus; j++)
                {
                    string currentBuildingId = "B" + BuildingId;
                    BuildingToCreate.Add(new Building
                    {
                        CId = "C" + i,
                        BuildingId = currentBuildingId,
                        Name = "C" + i + "B" + BuildingId,
                    });
                    BuildingId++;

                    for (int k = 0; k < FloorSumOfEachBuilding; k++)
                    {
                        string floorStr = (k + 1).ToString();
                        for (int ii = 0; ii < RoomSumOfEachfloor; ii++)
                        {
                            string roomNoSuffix = ii.ToString("D2");
                            ClassroomToCreate.Add(new Classroom
                            {
                                BuildingId = currentBuildingId,
                                ClassroomId = $"{currentBuildingId}_{floorStr}{roomNoSuffix}",
                                RoomNumber = $"{floorStr}{roomNoSuffix}",
                                Capacity = Capacity,
                                Type = type
                            });
                        }
                    }
                }
            }

            // 6. 插入校区、教学楼、教室数据（保持不变）
            // 6.1 插入校区
            var existingCampus = await _db.Queryable<Campus>()
                .Select(c => new { c.CId })
                .ToListAsync();
            var CampusToInsert = CampusToCreate
                .Where(newC => !existingCampus.Any(existing => existing.CId == newC.CId))
                .ToList();
            if (CampusToInsert.Any())
            {
                var campusResult = await _db.Insertable(CampusToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {campusResult} 条校区记录");
            }
            else
            {
                Console.WriteLine("所有校区信息已存在，无需插入");
            }

            // 6.2 插入教学楼
            var existingBuilding = await _db.Queryable<Building>()
                .Select(b => new { b.CId, b.BuildingId })
                .ToListAsync();
            var BuildingToInsert = BuildingToCreate
                .Where(newB => !existingBuilding.Any(existing =>
                    existing.CId == newB.CId && existing.BuildingId == newB.BuildingId
                ))
                .ToList();
            if (BuildingToInsert.Any())
            {
                var buildingResult = await _db.Insertable(BuildingToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {buildingResult} 条教学楼记录");
            }
            else
            {
                Console.WriteLine("所有教学楼信息已存在，无需插入");
            }

            // 6.3 插入教室
            var existingClassroom = await _db.Queryable<Classroom>()
                .Select(cr => new { cr.ClassroomId })
                .ToListAsync();
            var ClassroomToInsert = ClassroomToCreate
                .Where(newC => !existingClassroom.Any(existing => existing.ClassroomId == newC.ClassroomId))
                .ToList();
            if (ClassroomToInsert.Any())
            {
                var classroomResult = await _db.Insertable(ClassroomToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {classroomResult} 条教室记录");
            }
            else
            {
                Console.WriteLine("所有教室信息已存在，无需插入");
            }

            // 7. 生成并插入部门数据（保持不变）
            var existingBuildingIds = await _db.Queryable<Building>()
                .Select(b => b.BuildingId)
                .Distinct()
                .ToArrayAsync();
            if (existingBuildingIds.Length == 0)
            {
                Console.WriteLine("数据库中无教学楼数据，无法生成部门（部门需关联大楼）");
                return;
            }

            const int DepartmentSum = 15;
            var random = new Random();
            var usedDeptIds = new HashSet<string>();

            for (int i = 0; i < DepartmentSum; i++)
            {
                string deptId;
                do
                {
                    deptId = $"DEPT{i.ToString("D3")}";
                } while (!usedDeptIds.Add(deptId));

                int randomBuildingIndex = random.Next(0, existingBuildingIds.Length);
                string randomBuildingId = existingBuildingIds[randomBuildingIndex];

                var deptNames = new List<string>
        {
            "计算机学院", "电子信息工程学院", "工商管理学院", "外国语学院", "文学院",
            "数学与统计学院", "物理学院", "化学学院", "生命科学学院", "环境科学学院",
            "材料科学与工程学院", "机械工程学院", "土木工程学院", "经济学院", "法学院"
        };

                DepartmentToCreate.Add(new Department
                {
                    State = deptId,
                    Name = deptNames[i],
                    BuildingID = randomBuildingId
                });
            }

            var existingDepartment = await _db.Queryable<Department>()
                .Select(d => new { d.State })
                .ToListAsync();
            var DepartmentToInsert = DepartmentToCreate
                .Where(newD => !existingDepartment.Any(existing => existing.State == newD.State))
                .ToList();

            if (DepartmentToInsert.Any())
            {
                var deptResult = await _db.Insertable(DepartmentToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {deptResult} 条部门记录");
            }
            else
            {
                Console.WriteLine("所有部门信息已存在，无需插入");
            }

            // 8. 新增：生成并插入专业数据
            // 8.1 第一步：查询已存在的部门ID（确保专业关联真实部门）
            var existingDeptIds = await _db.Queryable<Department>()
                .Select(d => d.State) // Department表中部门编号字段是State（对应DEPT_ID）
                .Distinct()
                .ToArrayAsync();
            if (existingDeptIds.Length == 0)
            {
                Console.WriteLine("数据库中无部门数据，无法生成专业（专业需关联部门）");
                return;
            }

            // 8.2 第二步：配置专业生成参数
            const int MajorSum = 30; // 每个部门平均2个专业
            var usedMajorIds = new HashSet<string>(); // 确保专业ID唯一
            var majorNamesByDept = new Dictionary<string, List<string>>
    {
        // 按部门分类的专业名称（更贴合实际业务）
        {"计算机学院", new List<string>{"计算机科学与技术", "软件工程", "人工智能", "数据科学与大数据技术"}},
        {"电子信息工程学院", new List<string>{"电子信息工程", "通信工程", "微电子科学与工程", "自动化"}},
        {"工商管理学院", new List<string>{"工商管理", "市场营销", "会计学", "财务管理"}},
        {"外国语学院", new List<string>{"英语", "日语", "德语", "法语"}},
        {"文学院", new List<string>{"汉语言文学", "新闻学", "广告学", "历史学"}},
        {"数学与统计学院", new List<string>{"数学与应用数学", "统计学", "信息与计算科学"}},
        {"物理学院", new List<string>{"物理学", "应用物理学", "核工程与核技术"}},
        {"化学学院", new List<string>{"化学", "应用化学", "材料化学"}},
        {"生命科学学院", new List<string>{"生物科学", "生物技术", "生物工程"}},
        {"环境科学学院", new List<string>{"环境科学", "环境工程", "生态学"}},
        {"材料科学与工程学院", new List<string>{"材料科学与工程", "材料成型及控制工程"}},
        {"机械工程学院", new List<string>{"机械设计制造及其自动化", "机械电子工程", "工业设计"}},
        {"土木工程学院", new List<string>{"土木工程", "建筑环境与能源应用工程", "给排水科学与工程"}},
        {"经济学院", new List<string>{"经济学", "金融学", "国际经济与贸易"}},
        {"法学院", new List<string>{"法学", "知识产权", "社会工作"}}
    };

            // 8.3 第三步：生成专业数据
            for (int i = 0; i < MajorSum; i++)
            {
                // 生成唯一专业ID（格式：MAJOR001-MAJOR030）
                string majorId;
                do
                {
                    majorId = $"MAJOR{i.ToString("D3")}";
                } while (!usedMajorIds.Add(majorId));

                // 随机选择一个部门（确保关联已存在的部门）
                int randomDeptIndex = random.Next(0, existingDeptIds.Length);
                string deptId = existingDeptIds[randomDeptIndex];

                // 根据部门ID查询部门名称（用于匹配对应专业名称）
                var deptName = DepartmentToCreate.FirstOrDefault(d => d.State == deptId)?.Name
                              ?? "其他学院"; // 若未找到则使用默认值

                // 从该部门对应的专业名称列表中随机选择
                if (!majorNamesByDept.TryGetValue(deptName, out var deptMajors))
                {
                    deptMajors = new List<string> { "通用专业" }; // 兜底专业名称
                }
                int randomMajorNameIndex = random.Next(0, deptMajors.Count);
                string majorName = deptMajors[randomMajorNameIndex];

                // 随机生成教育体系（1-本科，2-专科，3-研究生）
                int eduSys = random.Next(1, 4);

                // 添加到待创建列表
                MajorToCreate.Add(new Major
                {
                    MajorId = majorId,
                    Name = majorName,
                    EduSys = eduSys,
                    DeptId = deptId // 关联部门ID（对应Department表的State字段）
                });
            }

            // 8.4 第四步：专业数据去重插入（与其他表逻辑一致）
            var existingMajor = await _db.Queryable<Major>()
                .Select(m => new { m.MajorId }) // 按专业ID去重
                .ToListAsync();
            var MajorToInsert = MajorToCreate
                .Where(newM => !existingMajor.Any(existing => existing.MajorId == newM.MajorId))
                .ToList();

            if (MajorToInsert.Any())
            {
                var majorResult = await _db.Insertable(MajorToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {majorResult} 条专业记录");
            }
            else
            {
                Console.WriteLine("所有专业信息已存在，无需插入");
            }
        }

        private async Task InitializeContest()
        {
            const bool DeleteContest = false;
            if (DeleteContest)
            {
                var ContestDeleteResult = await _db.Deleteable<Contest>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {ContestDeleteResult} 条竞赛信息");
            }
            var ContestToCreate = new List<Contest>();
            const int ContestSum = 20;
            DateTime ContestTime = new DateTime(2023, 1, 3);
            const string Grade = "国家级";
            //生成竞赛信息
            for (int i = 0; i < ContestSum; i++)
            {
                if (i < 10)
                {
                    ContestToCreate.Add(new Contest
                    {
                        ContestId = "CON00" + i,
                        Name = "CON00" + i,
                        ContestTime = ContestTime,
                        Grade = Grade,
                        State = "Y"


                    });
                }
                else if (i >= 10 && i < 100)
                {

                    if (i > 15)
                    {
                        ContestToCreate.Add(new Contest
                        {
                            ContestId = "CON0" + i,
                            Name = "CON0" + i,
                            ContestTime = ContestTime,
                            Grade = Grade,
                            State = "N"

                        });

                    }
                    else
                    {
                        ContestToCreate.Add(new Contest
                        {
                            ContestId = "CON0" + i,
                            Name = "CON0" + i,
                            ContestTime = ContestTime,
                            Grade = Grade,
                            State = "P"

                        });
                    }

                }
                else if (i >= 100)
                {
                    ContestToCreate.Add(new Contest
                    {
                        ContestId = "CON" + i,
                        Name = "CON" + i,
                        ContestTime = ContestTime,
                        Grade = Grade,
                        State = "Y"

                    });


                }
            }
            var existingContest = await _db.Queryable<Contest>()
                .Select(c => new { c.ContestId })
                .ToListAsync();

            var ContestToInsert = ContestToCreate
                .Where(newC => !existingContest.Any(
                    existing => existing.ContestId == newC.ContestId

                ))
                .ToList();
            if (ContestToInsert.Any())
            {
                var result = await _db.Insertable(ContestToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {result} 条竞赛记录");
            }
            else
            {
                Console.WriteLine("所有竞赛信息已存在，无需插入");
            }


        }
        private async Task InitializeClassClassroom()
        {
            const bool DeleteAll = false;
            var ClassClassroomToCreate = new List<Class_Classroom>();
            if (DeleteAll)
            {
                var ClassClassroomDeleteResult = await _db.Deleteable<TimeSlot>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {ClassClassroomDeleteResult} 条用户记录");
            }
            //获取数据库中现有的课程和教室
            var ClassIdList = await _db.Queryable<Class>().
                Select(c => new
                {
                    c.CourseId,
                    c.ClassId
                }).
                Distinct().
                ToArrayAsync();
            var ClassroomIdList = await _db.Queryable<Classroom>().
                Select(c =>
                    c.ClassroomId

                ).
                Distinct().
                ToArrayAsync();
            //参数配置
            string ChosenClassroom = "";
            const string Semester = "0";
            const string Year = "2025";
            //生成
            if (ClassIdList.Any())
            {
                foreach (var ClassId in ClassIdList)
                {

                    int RandomIndex = _random.Next(0, ClassroomIdList.Length);
                    ChosenClassroom = ClassroomIdList[RandomIndex];
                    ClassClassroomToCreate.Add(new Class_Classroom
                    {
                        CourseId = ClassId.CourseId,
                        ClassId = ClassId.ClassId,
                        Semester = Semester,
                        Year = Year,
                        ClassroomId = ChosenClassroom
                    });
                }
            }
            else
            {
                Console.WriteLine("班级列表为空");
            }
            var existingClassClassroom = await _db.Queryable<Class_Classroom>()
               .Select(cc => new { cc.ClassroomId, cc.ClassId, cc.CourseId })
               .ToListAsync();

            var ClassClassroomToInsert = ClassClassroomToCreate
                .Where(newC => !existingClassClassroom.Any(
                    existing => existing.ClassroomId == newC.ClassroomId
                    && existing.CourseId == newC.CourseId
                    && existing.ClassId == newC.ClassId

                ))
                .ToList();
            if (ClassClassroomToInsert.Any())
            {
                var result = await _db.Insertable(ClassClassroomToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {result} 条课程班教室记录");
            }
            else
            {
                Console.WriteLine("所有课程班教室信息已存在，无需插入");
            }

        }
        private async Task InitializeExam()
        {
            const bool DeleteExam = false;
            const bool DeleteExamPaper = false;
            const bool DeleteExamApply = false;
            const bool DeleteExamDelay = false;
            if (DeleteExam)
            {
                var ExamDeleteResult = await _db.Deleteable<Exams>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {ExamDeleteResult} 条考试记录");
            }
            if (DeleteExamPaper)
            {
                var ExamPaperDeleteResult = await _db.Deleteable<ExamPaper>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {ExamPaperDeleteResult} 条考试试卷记录");
            }
            if (DeleteExamApply)
            {
                var ExamApplyDeleteResult = await _db.Deleteable<ExamApply>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {ExamApplyDeleteResult} 条考试申请记录");

            }
            if (DeleteExamDelay)
            {
                var ExamDelayDeleteResult = await _db.Deleteable<ExamDelayApply>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 {ExamDelayDeleteResult} 条缓考记录");
            }
            var ExamToCreate = new List<Exams>();
            var ExamPaperToCreate = new List<ExamPaper>();
            var ExamApplyToCreate = new List<ExamApply>();
            var ExamDelayToCreate = new List<ExamDelayApply>();
            const int ExamSum = 10;
            const string PaperPath = @"E:\desktop\2023年全国乙卷高考理综试题.docx"; // 优化路径写法
            const int TimeSlotSum = 84;//TimeSlot总数
            const int Semester = 0;
            const int Year = 2025;
            const int ExamWeekSum = 2;
            byte[] PaperBytes = await System.IO.File.ReadAllBytesAsync(PaperPath);

            // 获取课程、教室、学生基础数据
            var CourseInfoList = await _db.Queryable<Course>()
                .Select(c => new { c.CourseId })
                .Distinct()
                .ToArrayAsync();
            var ClassroomInfoList = await _db.Queryable<Classroom>()
                .Select(c => new { c.ClassroomId })
                .Distinct()
                .ToArrayAsync();
            var StudentInfoList = await _db.Queryable<Student>()
                .Select(c => new { c.Id })
                .Distinct()
                .ToArrayAsync();

            // 随机生成考试课程和教室（去重）
            var ExamCourseList = new List<int>();//考试课程索引列表
            while (ExamCourseList.Count != ExamSum)
            {
                int RandomIndex = _random.Next(0, CourseInfoList.Length);
                if (!ExamCourseList.Contains(RandomIndex))
                    ExamCourseList.Add(RandomIndex);
            }
            var ExamClassroomList = new List<int>();//考试教室索引列表
            while (ExamClassroomList.Count != ExamSum)
            {
                int RandomIndex = _random.Next(0, ClassroomInfoList.Length);
                if (!ExamClassroomList.Contains(RandomIndex))// 新增教室去重
                    ExamClassroomList.Add(RandomIndex);
            }

            // 生成考试数据
            for (int i = 0; i < ExamSum; i++)
            {
                int RandomTimeId = _random.Next(0, TimeSlotSum);
                int RandomWeek = _random.Next(0, ExamWeekSum);
                ExamToCreate.Add(new Exams
                {
                    ExamId = "E" + i,
                    CourseId = CourseInfoList[ExamCourseList[i]].CourseId,
                    ClassroomId = ClassroomInfoList[ExamClassroomList[i]].ClassroomId,
                    TimeSlotId = RandomTimeId.ToString(),
                    Semester = Semester,
                    Year = Year,
                    Week = RandomWeek
                });
            }

            // 插入考试数据（去重）
            var existingExam = await _db.Queryable<Exams>()
                .Select(e => new { e.ExamId })
                .ToListAsync();
            var ExamToInsert = ExamToCreate
                .Where(newE => !existingExam.Any(existing => existing.ExamId == newE.ExamId))
                .ToList();
            if (ExamToInsert.Any())
            {
                var examResult = await _db.Insertable(ExamToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {examResult} 条考试记录");
            }
            else
            {
                Console.WriteLine("所有考试信息已存在，无需插入");
            }

            // 获取考试列表用于生成试卷
            var ExamIdList = await _db.Queryable<Exams>()
                .Select(c => new { c.ExamId })
                .Distinct()
                .ToArrayAsync();

            // 生成试卷数据
            for (int i = 0; i < ExamIdList.Length; i++)
            {
                ExamPaperToCreate.Add(new ExamPaper
                {
                    ExamId = ExamIdList[i].ExamId,
                    Paper = PaperBytes,
                });
            }

            // 插入试卷数据（去重：基于ExamId，假设ExamId是唯一标识）
            var existingPaper = await _db.Queryable<ExamPaper>()
                .Select(p => new { p.ExamId })
                .ToListAsync();
            var paperToInsert = ExamPaperToCreate
                .Where(newP => !existingPaper.Any(existing => existing.ExamId == newP.ExamId))
                .ToList();
            if (paperToInsert.Any())
            {
                var paperResult = await _db.Insertable(paperToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {paperResult} 条试卷记录");
            }
            else
            {
                Console.WriteLine("所有试卷信息已存在，无需插入");
            }

            // 生成考试申请数据
            const int ApplySum = 10;
            const string ApplyInformation = "666";
            var ExamApplyCourseList = new List<int>();//考试申请课程索引列表
            while (ExamApplyCourseList.Count != ApplySum)
            {
                int RandomIndex = _random.Next(0, CourseInfoList.Length);
                if (!ExamApplyCourseList.Contains(RandomIndex))
                    ExamApplyCourseList.Add(RandomIndex);
            }
            var ExamApplyClassroomList = new List<int>();//考试申请教室索引列表
            while (ExamApplyClassroomList.Count != ApplySum)
            {
                int RandomIndex = _random.Next(0, ClassroomInfoList.Length);
                if (!ExamApplyClassroomList.Contains(RandomIndex))// 新增教室去重
                    ExamApplyClassroomList.Add(RandomIndex);
            }
            const string AllState = "YNP";//申请状态：Y-通过，N-未通过，P-待审核
            for (int i = 0; i < ApplySum; i++)
            {
                int RandomTimeId = _random.Next(0, TimeSlotSum);
                int RandomWeek = _random.Next(0, ExamWeekSum);
                int RandomState = _random.Next(0, AllState.Length);
                ExamApplyToCreate.Add(new ExamApply
                {
                    ApplyId = "A" + i,
                    CourseId = CourseInfoList[ExamApplyCourseList[i]].CourseId,
                    ClassroomId = ClassroomInfoList[ExamApplyClassroomList[i]].ClassroomId,
                    TimeSlotId = RandomTimeId.ToString(),
                    Semester = Semester,
                    Year = Year,
                    Week = RandomWeek,
                    State = AllState[RandomState].ToString(),
                    PaperFileName = PaperPath,
                    Information = ApplyInformation
                });
            }

            // 插入考试申请数据（去重：基于ApplyId）
            var existingApply = await _db.Queryable<ExamApply>()
                .Select(a => new { a.ApplyId })
                .ToListAsync();
            var applyToInsert = ExamApplyToCreate
                .Where(newA => !existingApply.Any(existing => existing.ApplyId == newA.ApplyId))
                .ToList();
            if (applyToInsert.Any())
            {
                var applyResult = await _db.Insertable(applyToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {applyResult} 条考试申请记录");
            }
            else
            {
                Console.WriteLine("所有考试申请信息已存在，无需插入");
            }

            // 生成缓考申请数据
            const int DelaySum = 30;
            const string DelayInformation = "555";
            var ExamDelayCourseList = new List<int>();//缓考课程索引列表
            while (ExamDelayCourseList.Count != DelaySum)
            {
                int RandomIndex = _random.Next(0, CourseInfoList.Length);
                ExamDelayCourseList.Add(RandomIndex);
            }
            var ExamDelayStudentList = new List<int>();//缓考学生索引列表
            while (ExamDelayStudentList.Count != DelaySum)
            {
                int RandomIndex = _random.Next(0, StudentInfoList.Length);
                ExamDelayStudentList.Add(RandomIndex);
            }
            for (int i = 0; i < DelaySum; i++)
            {
                int RandomState = _random.Next(0, AllState.Length);
                ExamDelayToCreate.Add(new ExamDelayApply
                {
                    ApplyId = "D" + i,
                    CourseId = CourseInfoList[ExamDelayCourseList[i]].CourseId,
                    StudentId = StudentInfoList[ExamDelayStudentList[i]].Id,
                    State = AllState[RandomState].ToString(),
                    Information = DelayInformation
                });
            }

            // 插入缓考申请数据（去重：基于ApplyId）
            var existingDelay = await _db.Queryable<ExamDelayApply>()
                .Select(d => new { d.ApplyId })
                .ToListAsync();
            var delayToInsert = ExamDelayToCreate
                .Where(newD => !existingDelay.Any(existing => existing.ApplyId == newD.ApplyId))
                .ToList();
            if (delayToInsert.Any())
            {
                var delayResult = await _db.Insertable(delayToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {delayResult} 条缓考申请记录");
            }
            else
            {
                Console.WriteLine("所有缓考申请信息已存在，无需插入");
            }
        }

        /// <summary>
        /// 初始化教师监考安排(TEACHER_EXAM)和教师授课关系(TEACHES)模拟数据
        /// 核心规则：每场考试2位教师监考，每门课程1位教师授课，教师从TEACHER表随机选择
        /// 依赖表：TEACHER(教师)、Exams(考试)、Course(课程)、Class(班级)（需先存在数据）
        /// </summary>
        private async Task InitializeTeacherRelations()
        {
            // 1. 定义删除开关
            const bool DeleteTeacherExam = true;
            const bool DeleteTeaches = false;

            // 2. 执行删除操作
            if (DeleteTeacherExam)
            {
                var teacherExamDeleteCount = await _db.Deleteable<TeacherExam>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 TEACHER_EXAM 表 {teacherExamDeleteCount} 条监考记录");
            }
            if (DeleteTeaches)
            {
                var teachesDeleteCount = await _db.Deleteable<Teaches>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 TEACHES 表 {teachesDeleteCount} 条授课记录");
            }

            // 3. 初始化待创建列表
            var teacherExamToCreate = new List<TeacherExam>();
            var teachesToCreate = new List<Teaches>();

            // 4. 查询依赖表数据（核心：从Class表获取ClassId、CourseId、Semester、Year，避免手动生成）
            // 假设Class表含Semester（学期）、Year（学年）字段，与Teaches表字段对应
            var classWithAllFields = await _db.Queryable<Class>()
                .Select(cl => new
                {
                    cl.ClassId,
                    cl.CourseId,  // Class表关联的课程ID
                    cl.Semester,  // Class表存储的学期（匹配Teaches表Semester）
                    cl.Year       // Class表存储的学年（匹配Teaches表Year）
                })
                .Distinct()
                .ToListAsync();
            var existingTeacherIds = await _db.Queryable<Teacher>().Select(t => t.TeacherId).Distinct().ToArrayAsync();
            var existingExamIds = await _db.Queryable<Exams>().Select(e => e.ExamId).Distinct().ToArrayAsync();

            // 5. 依赖数据校验（确保Class表字段完整有效，教师表/考试表有数据）
            var missingTables = new List<string>();
            if (classWithAllFields.Count == 0) missingTables.Add("Class(班级表)");
            else
            {
                if (classWithAllFields.Any(cl => string.IsNullOrEmpty(cl.CourseId))) missingTables.Add("Class(班级表存在无CourseId的记录)");
                if (classWithAllFields.Any(cl => cl.Semester == null)) missingTables.Add("Class(班级表存在无Semester的记录)");
                if (classWithAllFields.Any(cl => cl.Year == null)) missingTables.Add("Class(班级表存在无Year的记录)");
            }
            if (existingTeacherIds.Length == 0) missingTables.Add("TEACHER(教师表)");
            if (existingExamIds.Length == 0) missingTables.Add("Exams(考试表)");

            if (missingTables.Any())
            {
                Console.WriteLine($"缺失基础表数据/数据无效，终止流程：{string.Join("、", missingTables)}");
                return;
            }

            // 6. 基础配置
            const int TeacherCountPerExam = 2;         // 每场考试固定2位教师
            var usedExamTeacherPairs = new HashSet<string>(); // 避免监考记录重复
            var usedTeachCombos = new HashSet<string>();    // 避免授课记录重复（ClassId+CourseId+Semester+Year唯一）

            // 7. 生成TEACHER_EXAM数据（每场考试2位教师，保留原规则）
            foreach (var examId in existingExamIds)
            {
                var selectedTeachers = existingTeacherIds
                    .OrderBy(_ => _random.Next())
                    .Take(TeacherCountPerExam)
                    .ToList();

                foreach (var teacherId in selectedTeachers)
                {
                    string uniqueKey = $"{teacherId}_{examId}";
                    if (usedExamTeacherPairs.Add(uniqueKey))
                    {
                        teacherExamToCreate.Add(new TeacherExam
                        {
                            TeacherId = teacherId,
                            ExamId = examId
                        });
                    }
                }
            }

            // 8. 生成TEACHES数据（核心：所有外键/关键字段均来自Class表，数据量与Class表一致）
            foreach (var classData in classWithAllFields)
            {
                var classId = classData.ClassId;
                var courseId = classData.CourseId;    // 来自Class表：班级关联的课程ID
                var semester = classData.Semester.ToString(); // 来自Class表：班级对应的学期（转字符串匹配Teaches表类型）
                var year = classData.Year.ToString();         // 来自Class表：班级对应的学年（转字符串匹配Teaches表类型）
                var teacherId = existingTeacherIds[_random.Next(existingTeacherIds.Length)]; // 随机选教师（符合需求）

                // 唯一标识：基于Class表字段组合，避免重复（ClassId+CourseId+Semester+Year已在Class表唯一）
                string uniqueKey = $"{classId}_{courseId}_{semester}_{year}";
                if (usedTeachCombos.Add(uniqueKey))
                {
                    teachesToCreate.Add(new Teaches
                    {
                        TeacherId = teacherId,
                        CourseId = courseId,    // 来自Class表
                        ClassId = classId,      // 来自Class表
                        Semester = semester,    // 来自Class表
                        Year = year             // 来自Class表
                    });
                }
            }

            // 9. 插入TEACHER_EXAM数据
            var existingTeacherExamPairs = await _db.Queryable<TeacherExam>()
                .Select(te => new { te.TeacherId, te.ExamId })
                .ToListAsync();
            var teacherExamToInsert = teacherExamToCreate
                .Where(newTe => !existingTeacherExamPairs.Any(existing =>
                    existing.TeacherId == newTe.TeacherId && existing.ExamId == newTe.ExamId
                ))
                .ToList();

            if (teacherExamToInsert.Any())
            {
                var count = await _db.Insertable(teacherExamToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入 TEACHER_EXAM 表 {count} 条监考记录");
            }
            else
            {
                Console.WriteLine("TEACHER_EXAM 表所有监考记录已存在");
            }

            // 10. 插入TEACHES数据（数据量=Class表数据量，所有关键字段来自Class表）
            var existingTeachCombos = await _db.Queryable<Teaches>()
                .Select(t => new { t.CourseId, t.ClassId, t.Semester, t.Year })
                .ToListAsync();
            var teachesToInsert = teachesToCreate
                .Where(newTeach => !existingTeachCombos.Any(existing =>
            
                    existing.CourseId == newTeach.CourseId &&
                    existing.ClassId == newTeach.ClassId &&
                    existing.Semester == newTeach.Semester &&
                    existing.Year == newTeach.Year
                ))
                .ToList();

            Console.WriteLine($"Class表数据量：{classWithAllFields.Count} 条");
            Console.WriteLine($"TEACHES表待插入数据量：{teachesToInsert.Count} 条");
            if (teachesToInsert.Any())
            {
                var count = await _db.Insertable(teachesToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入 TEACHES 表 {count} 条授课记录");
            }
            else
            {
                Console.WriteLine("TEACHES 表所有授课记录已存在");
            }
        }

        private async Task InitializeTakes() {
            var ClassList = await _db.Queryable<Class>().Select<Class>().ToListAsync();
            var StudentList = await _db.Queryable<Student>().Select<Student>().ToListAsync();
            var TakeToCreate = new List<Takes>();
            const bool ClearTake = false;
            if (ClearTake)
            {
                var TakeDeleteCount = await _db.Deleteable<Takes>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 TEACHER_EXAM 表 {TakeDeleteCount} 条上课记录");
            }
            const int StudentSumOfEachClass = 50;//每个班级学生数量
            List<string> ChosenStudentList= new List<string>();
            foreach (var Class in ClassList)
            {
                ChosenStudentList.Clear();
                for (int i = 0; i < StudentSumOfEachClass; i++)
                {
                    //随机选一名学生
                    int ChosenIndex = _random.Next(0, StudentList.Count);
                   
                    string ChosenStudent = StudentList[ChosenIndex].Id;

                    if (ChosenStudentList.Contains(ChosenStudent))
                    {

                        i--;
                        Console.WriteLine($"出现重复 {ChosenStudent}");
                    }
                    else
                    {
                        ChosenStudentList.Add(ChosenStudent);
                        TakeToCreate.Add(new Takes
                        {
                            StudentId = ChosenStudent,
                            CourseId = Class.CourseId,
                            ClassId = Class.ClassId,
                            Semester = int.Parse(Class.Semester),
                            Year = int.Parse(Class.Year),
                        });
                    }
                    

                }
            }
            Console.WriteLine("完成上课信息的创建");
            var existingTake = await _db.Queryable<Takes>()
                .Select<Takes>()
                .ToListAsync();
            var TakeToInsert = TakeToCreate
                .Where(newT => !existingTake.Any(existing => existing.StudentId == newT.StudentId
                                                          && existing.CourseId == newT.CourseId
                                                          && existing.ClassId == newT.ClassId
                                                          && existing.Year == newT.Year
                                                          && existing.Semester == newT.Semester                                                  
                                                          ))
                .ToList();
            if (TakeToInsert.Any())
            {
                var examResult = await _db.Insertable(TakeToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {examResult} 条上课记录");
            }


        }

        private async Task InitializeIS()
        {
            var TeacherList = await _db.Queryable<Teacher>().Select<Teacher>().ToListAsync();
            var StudentList = await _db.Queryable<Student>().Select<Student>().ToListAsync();
            var ISTeacherToCreate = new List<IsTeacher>();
            var ISStudentToCreate = new List<IsStudent>();
            const string SelectionId = "SEL001";
            const int Capacity = 12;
            const int StudentSumOfEachInstructor = 6;
            const bool ClearIST = false;
            const bool ClearISS = false;
            if (ClearIST)
            {
                var ISTDeleteCount = await _db.Deleteable<IsTeacher>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 IsTeacher 表 {ISTDeleteCount} 条记录");
            }
            if (ClearISS)
            {
                var ISSDeleteCount = await _db.Deleteable<IsStudent>().ExecuteCommandAsync();
                Console.WriteLine($"已删除 IsStudent 表 {ISSDeleteCount} 条记录");
            }
            //初始化参与选导师的教师
            foreach (var Teacher in TeacherList)
            {
                ISTeacherToCreate.Add(new IsTeacher
                {
                    TeacherId = Teacher.TeacherId,
                    SelectionId = SelectionId,
                    Capacity = Capacity
                });
            }
            //初始化已选学生
            var ChosenStudentList = new List<string>();
            foreach (var Teacher in TeacherList)
            {
                ChosenStudentList.Clear();   
                for (int i = 0; i < StudentSumOfEachInstructor; i++)
                {
                    int ChosenStudentIndex = _random.Next(0, StudentList.Count);
                    string ChonsenStudentId = StudentList[ChosenStudentIndex].Id;
                    if (ChosenStudentList.Contains(ChonsenStudentId))
                    {
                        i--;
                        continue;
                    }
                    else
                    {
                        ChosenStudentList.Add(ChonsenStudentId);
                        ISStudentToCreate.Add(new IsStudent
                        {
                            StudentId = ChonsenStudentId,
                            InstructorId = Teacher.TeacherId,
                            Status = "Y"
                        });

                    }

                }
            }
            var existingISTeacher = await _db.Queryable<IsTeacher>()
                .Select<IsTeacher>()
                .ToListAsync();
            var ISTeacherToInsert = ISTeacherToCreate
                .Where(newT => !existingISTeacher.Any(existing => existing.SelectionId == newT.SelectionId
                                                          && existing.TeacherId == newT.TeacherId
                                                          
                                                          ))
                 .ToList();
            if (ISTeacherToInsert.Any())
            {
                var ISTeacherResult = await _db.Insertable(ISTeacherToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {ISTeacherResult} 条导师教师记录");
            }

            var existingISStudent = await _db.Queryable<IsStudent>()
                .Select<IsStudent>()
                .ToListAsync();
            var ISStudentToInsert = ISStudentToCreate
                .Where(newT => !existingISStudent.Any(existing => existing.StudentId == newT.StudentId
                                                          && existing.InstructorId == newT.InstructorId

                                                          ))
                 .ToList();
            if (ISStudentToInsert.Any())
            {
                var ISStudenResult = await _db.Insertable(ISStudentToInsert).ExecuteCommandAsync();
                Console.WriteLine($"插入了 {ISStudenResult} 条导师学生记录");
            }

        }
    }

}



