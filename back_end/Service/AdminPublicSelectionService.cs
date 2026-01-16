using Interface;
using Microsoft.Extensions.Logging;
using Model.Dto.AdminPublish;
using Model.Entitys;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AdminPublicSelectionService : IAdminPublicSelectionService
    {
        private readonly ISqlSugarClient _db;
        private readonly ILogger<AdminPublicSelectionService> _logger;

        public AdminPublicSelectionService(ISqlSugarClient db, ILogger<AdminPublicSelectionService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<AdminPublicSelectionDto>> GetAllSelectionsAsync()
        {
            try
            {
                var selections = await _db.Queryable<Selection>()
                    .OrderBy(s => s.BeginTime, OrderByType.Desc)
                    .ToListAsync();

                var result = new List<AdminPublicSelectionDto>();

                foreach (var selection in selections)
                {
                    var dto = await ConvertToAdminPublicSelectionDto(selection);
                    result.Add(dto);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取所有选课时间段失败");
                throw;
            }
        }

        public async Task<AdminPublicSelectionDto> GetSelectionByIdAsync(string selectionId)
        {
            try
            {
                var selection = await _db.Queryable<Selection>()
                    .Where(s => s.SelectionId == selectionId)
                    .FirstAsync();

                if (selection == null)
                    throw new Exception($"未找到ID为 {selectionId} 的选课时间段");

                return await ConvertToAdminPublicSelectionDto(selection);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取选课时间段详情失败");
                throw;
            }
        }

        public async Task<bool> CreateSelectionAsync(CreateSelectionDto dto)
        {
            try
            {
                _logger.LogInformation("开始创建选课时间段");
                _logger.LogInformation($"传入参数: Information={dto.Information}, BeginTime={dto.BeginTime}, EndTime={dto.EndTime}, " +
                                      $"Type={dto.Type}, Semester={dto.Semester}, Year={dto.Year}, " +
                                      $"CourseIds={string.Join(",", dto.CourseIds)}, MajorIds={string.Join(",", dto.MajorIds)}");

                // 验证开始时间早于结束时间
                if (dto.BeginTime >= dto.EndTime)
                {
                    _logger.LogWarning("开始时间必须早于结束时间");
                    return false;
                }

                // 生成选课时间段ID
                var selectionId = await GenerateUniqueSelectionId();
                _logger.LogInformation($"生成的选课时间段ID: {selectionId}");

                // 开启事务
                var result = await _db.Ado.UseTranAsync(async () =>
                {
                    // 插入选课时间段 - 确保包含所有必要字段
                    var selection = new Selection
                    {
                        SelectionId = selectionId,
                        Information = dto.Information,
                        BeginTime = dto.BeginTime,
                        EndTime = dto.EndTime,
                        Type = dto.Type,
                        Semester = dto.Semester,
                        Year = dto.Year,
                        IsProcessed = "0"
                    };

                    var insertResult = await _db.Insertable(selection).ExecuteCommandAsync();
                    _logger.LogInformation($"插入选课时间段结果: {insertResult} 行受影响");

                    if (insertResult <= 0)
                        throw new Exception("插入选课时间段失败");

                    // 添加课程关联
                    if (dto.CourseIds != null && dto.CourseIds.Any())
                    {
                        var selectionCourses = dto.CourseIds.Select(courseId => new SelectionCourse
                        {
                            SelectionId = selectionId,
                            CourseId = courseId
                        }).ToList();

                        var courseResult = await _db.Insertable(selectionCourses).ExecuteCommandAsync();
                        _logger.LogInformation($"添加课程关联结果: {courseResult} 行受影响");

                        if (courseResult <= 0)
                            throw new Exception("添加课程关联失败");
                    }
                    else
                    {
                        _logger.LogWarning("未提供任何课程ID");
                    }

                    // 添加专业关联
                    if (dto.MajorIds != null && dto.MajorIds.Any())
                    {
                        var selectionMajors = dto.MajorIds.Select(majorId => new SelectionMajor
                        {
                            SelectionId = selectionId,
                            MajorId = majorId
                        }).ToList();

                        var majorResult = await _db.Insertable(selectionMajors).ExecuteCommandAsync();
                        _logger.LogInformation($"添加专业关联结果: {majorResult} 行受影响");

                        if (majorResult <= 0)
                            throw new Exception("添加专业关联失败");
                    }
                    else
                    {
                        _logger.LogWarning("未提供任何专业ID");
                    }
                });

                if (!result.IsSuccess && result.ErrorException != null)
                {
                    _logger.LogError(result.ErrorException, "创建选课时间段时发生事务错误");
                    throw result.ErrorException;
                }

                _logger.LogInformation($"创建选课时间段成功: {result.IsSuccess}");
                return result.IsSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"创建选课时间段失败: {ex.Message}");
                return false;
            }
        }

        // 新增方法：生成唯一选课时间段ID
        private async Task<string> GenerateUniqueSelectionId()
        {
            string selectionId;
            var random = new Random();
            var exists = true;
            var attempts = 0;

            do
            {
                // 使用时间戳 + 随机数生成唯一ID
                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                var randomNum = random.Next(100, 999);
                selectionId = $"SEL{randomNum}";

                // 检查ID是否已存在
                exists = await _db.Queryable<Selection>()
                    .Where(s => s.SelectionId == selectionId)
                    .AnyAsync();

                attempts++;

                // 防止无限循环
                if (attempts > 10)
                    throw new Exception("无法生成唯一的选课时间段ID");

            } while (exists);

            return selectionId;
        }

        // 添加获取所有课程ID的方法
        public async Task<List<string>> GetAllCourseIdsAsync()
        {
            try
            {
                return await _db.Queryable<Course>()
                    .Select(c => c.CourseId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取所有课程ID失败");
                throw;
            }
        }

        // 添加获取所有专业ID的方法
        public async Task<List<string>> GetAllMajorIdsAsync()
        {
            try
            {
                return await _db.Queryable<Major>()
                    .Select(m => m.MajorId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取所有专业ID失败");
                throw;
            }
        }

        public async Task<bool> UpdateSelectionAsync(UpdateSelectionDto dto)
        {
            try
            {
                // 验证选课时间段是否存在
                var existingSelection = await _db.Queryable<Selection>()
                    .Where(s => s.SelectionId == dto.SelectionId)
                    .FirstAsync();

                if (existingSelection == null)
                    throw new Exception($"未找到ID为 {dto.SelectionId} 的选课时间段");

                // 只验证开始时间早于结束时间
                if (dto.BeginTime.HasValue && dto.EndTime.HasValue && dto.BeginTime.Value >= dto.EndTime.Value)
                    return false;

                // 开启事务
                var result = await _db.Ado.UseTranAsync(async () =>
                {
                    // 更新选课时间段基本信息
                    if (!string.IsNullOrEmpty(dto.Information) || dto.BeginTime.HasValue || dto.EndTime.HasValue ||
                        dto.Type.HasValue || dto.Semester.HasValue || dto.Year.HasValue)
                    {
                        var updateable = _db.Updateable<Selection>()
                            .Where(s => s.SelectionId == dto.SelectionId);

                        if (!string.IsNullOrEmpty(dto.Information))
                            updateable = updateable.SetColumns(s => s.Information == dto.Information);

                        if (dto.BeginTime.HasValue)
                            updateable = updateable.SetColumns(s => s.BeginTime == dto.BeginTime.Value);

                        if (dto.EndTime.HasValue)
                            updateable = updateable.SetColumns(s => s.EndTime == dto.EndTime.Value);

                        if (dto.Type.HasValue)
                            updateable = updateable.SetColumns(s => s.Type == dto.Type.Value);

                        if (dto.Semester.HasValue)
                            updateable = updateable.SetColumns(s => s.Semester == dto.Semester.Value);

                        if (dto.Year.HasValue)
                            updateable = updateable.SetColumns(s => s.Year == dto.Year.Value);

                        await updateable.ExecuteCommandAsync();
                    }

                    // 更新课程关联
                    if (dto.CourseIds != null)
                    {
                        // 先删除现有关联
                        await _db.Deleteable<SelectionCourse>()
                            .Where(sc => sc.SelectionId == dto.SelectionId)
                            .ExecuteCommandAsync();

                        // 添加新关联
                        if (dto.CourseIds.Any())
                        {
                            var selectionCourses = dto.CourseIds.Select(courseId => new SelectionCourse
                            {
                                SelectionId = dto.SelectionId,
                                CourseId = courseId
                            }).ToList();

                            await _db.Insertable(selectionCourses).ExecuteCommandAsync();
                        }
                    }

                    // 更新专业关联
                    if (dto.MajorIds != null)
                    {
                        // 先删除现有关联
                        await _db.Deleteable<SelectionMajor>()
                            .Where(sm => sm.SelectionId == dto.SelectionId)
                            .ExecuteCommandAsync();

                        // 添加新关联
                        if (dto.MajorIds.Any())
                        {
                            var selectionMajors = dto.MajorIds.Select(majorId => new SelectionMajor
                            {
                                SelectionId = dto.SelectionId,
                                MajorId = majorId
                            }).ToList();

                            await _db.Insertable(selectionMajors).ExecuteCommandAsync();
                        }
                    }
                });

                return result.IsSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新选课时间段失败");
                return false;
            }
        }

        public async Task<bool> DeleteSelectionAsync(string selectionId)
        {
            try
            {
                // 开启事务
                var result = await _db.Ado.UseTranAsync(async () =>
                {
                    // 删除课程关联
                    await _db.Deleteable<SelectionCourse>()
                        .Where(sc => sc.SelectionId == selectionId)
                        .ExecuteCommandAsync();

                    // 删除专业关联
                    await _db.Deleteable<SelectionMajor>()
                        .Where(sm => sm.SelectionId == selectionId)
                        .ExecuteCommandAsync();

                    // 删除选课时间段
                    await _db.Deleteable<Selection>()
                        .Where(s => s.SelectionId == selectionId)
                        .ExecuteCommandAsync();
                });

                return result.IsSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除选课时间段失败");
                return false;
            }
        }

        public async Task<bool> AddCoursesToSelectionAsync(string selectionId, List<string> courseIds)
        {
            try
            {
                if (!courseIds.Any()) return true;

                // 获取已存在的课程ID
                var existingCourseIds = await _db.Queryable<SelectionCourse>()
                    .Where(sc => sc.SelectionId == selectionId)
                    .Select(sc => sc.CourseId)
                    .ToListAsync();

                // 过滤掉已存在的课程
                var newCourseIds = courseIds.Except(existingCourseIds).ToList();

                if (!newCourseIds.Any()) return true;

                var selectionCourses = newCourseIds.Select(courseId => new SelectionCourse
                {
                    SelectionId = selectionId,
                    CourseId = courseId
                }).ToList();

                return await _db.Insertable(selectionCourses).ExecuteCommandAsync() > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "添加课程到选课时间段失败");
                return false;
            }
        }

        public async Task<bool> RemoveCoursesFromSelectionAsync(string selectionId, List<string> courseIds)
        {
            try
            {
                if (!courseIds.Any()) return true;

                return await _db.Deleteable<SelectionCourse>()
                    .Where(sc => sc.SelectionId == selectionId && courseIds.Contains(sc.CourseId))
                    .ExecuteCommandAsync() > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "从选课时间段移除课程失败");
                return false;
            }
        }

        public async Task<bool> AddMajorsToSelectionAsync(string selectionId, List<string> majorIds)
        {
            try
            {
                if (!majorIds.Any()) return true;

                // 获取已存在的专业ID
                var existingMajorIds = await _db.Queryable<SelectionMajor>()
                    .Where(sm => sm.SelectionId == selectionId)
                    .Select(sm => sm.MajorId)
                    .ToListAsync();

                // 过滤掉已存在的专业
                var newMajorIds = majorIds.Except(existingMajorIds).ToList();

                if (!newMajorIds.Any()) return true;

                var selectionMajors = newMajorIds.Select(majorId => new SelectionMajor
                {
                    SelectionId = selectionId,
                    MajorId = majorId
                }).ToList();

                return await _db.Insertable(selectionMajors).ExecuteCommandAsync() > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "添加专业到选课时间段失败");
                return false;
            }
        }

        public async Task<bool> RemoveMajorsFromSelectionAsync(string selectionId, List<string> majorIds)
        {
            try
            {
                if (!majorIds.Any()) return true;

                return await _db.Deleteable<SelectionMajor>()
                    .Where(sm => sm.SelectionId == selectionId && majorIds.Contains(sm.MajorId))
                    .ExecuteCommandAsync() > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "从选课时间段移除专业失败");
                return false;
            }
        }

        public async Task<bool> IsSelectionTimeValidAsync(DateTime beginTime, DateTime endTime, string? excludeSelectionId = null)
        {
            try
            {
                // 只验证开始时间早于结束时间
                if (beginTime >= endTime)
                    return false;

                return true; // 允许时间段重叠
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "验证选课时间有效性失败");
                return false;
            }
        }

        public async Task<bool> ProcessSelectionResultAsync(string selectionId, bool forceProcess = false)
        {
            try
            {
                // 获取选课时间段信息
                var selection = await _db.Queryable<Selection>()
                    .Where(s => s.SelectionId == selectionId)
                    .FirstAsync();

                if (selection == null)
                    throw new Exception($"未找到ID为 {selectionId} 的选课时间段");

                // 检查是否已处理
                if (selection.IsProcessed == "1" && !forceProcess)
                    throw new Exception("该选课时间段已处理过结果，如需重新处理请使用强制处理");

                // 检查选课是否已结束（如果未结束且不强制处理，则返回失败）
                if (!forceProcess && DateTime.Now < selection.EndTime)
                    throw new Exception("选课尚未结束，无法处理结果");

                // 获取该选课时间段关联的所有课程ID
                var selectionCourseIds = await _db.Queryable<SelectionCourse>()
                    .Where(sc => sc.SelectionId == selectionId)
                    .Select(sc => sc.CourseId)
                    .ToListAsync();

                if (!selectionCourseIds.Any())
                    throw new Exception("该选课时间段没有关联任何课程");

                // 开启事务
                var result = await _db.Ado.UseTranAsync(async () =>
                {
                    // 获取该选课时间段的所有选课记录（只包含关联课程的记录）
                    var selectionStudents = await _db.Queryable<SelectionStudent>()
                        .Where(ss => selectionCourseIds.Contains(ss.CourseId) &&
                                    (ss.Status == "P" || ss.Status == "C"))
                        .ToListAsync();

                    _logger.LogInformation($"找到 {selectionStudents.Count} 条选课记录需要处理");

                    // 按课程和班级分组处理
                    var classGroups = selectionStudents.GroupBy(ss => new { ss.CourseId, ss.ClassId });

                    _logger.LogInformation($"按课程和班级分组后得到 {classGroups.Count()} 个组");

                    foreach (var group in classGroups)
                    {
                        var courseId = group.Key.CourseId;
                        var classId = group.Key.ClassId;
                        var studentsInClass = group.ToList();

                        _logger.LogInformation($"处理课程 {courseId} 班级 {classId}，有 {studentsInClass.Count} 名学生");

                        // 获取班级容量
                        var classInfo = await _db.Queryable<Class>()
                            .Where(c => c.CourseId == courseId && c.ClassId == classId)
                            .Select(c => new { c.Capacity })
                            .FirstAsync();

                        if (classInfo == null)
                        {
                            _logger.LogWarning($"未找到课程 {courseId} 班级 {classId} 的容量信息，跳过处理");
                            continue;
                        }

                        int capacity = classInfo.Capacity;
                        int currentCount = studentsInClass.Count;

                        _logger.LogInformation($"课程 {courseId} 班级 {classId} 容量: {capacity}, 当前选课人数: {currentCount}");

                        // 根据选课类型处理超员情况
                        if (currentCount > capacity)
                        {
                            _logger.LogInformation($"课程 {courseId} 班级 {classId} 超员，处理类型: {(selection.Type == 0 ? "随机踢人" : "人满为止")}");

                            if (selection.Type == 0) // 随机踢人
                            {
                                // 随机排序并选择前capacity个学生
                                var random = new Random();
                                var selectedStudents = studentsInClass.OrderBy(x => random.Next()).Take(capacity).ToList();
                                var unselectedStudents = studentsInClass.Except(selectedStudents).ToList();

                                _logger.LogInformation($"随机踢人模式: 选中 {selectedStudents.Count} 人，踢出 {unselectedStudents.Count} 人");

                                // 更新学生状态
                                foreach (var student in selectedStudents)
                                {
                                    student.Status = "C"; // 已选择
                                    await _db.Updateable(student).ExecuteCommandAsync();
                                    _logger.LogInformation($"学生 {student.StudentId} 被选中");
                                }

                                foreach (var student in unselectedStudents)
                                {
                                    student.Status = "N"; // 未选择
                                    student.ClassId = "0"; // 重置班级选择
                                    await _db.Updateable(student).ExecuteCommandAsync();
                                    _logger.LogInformation($"学生 {student.StudentId} 被踢出");
                                }
                            }
                            else // 人满为止（Type=1）
                            {
                                _logger.LogWarning($"人满为止模式下课程 {courseId} 班级 {classId} 出现超员，需要手动处理");
                                // 这种情况下理论上不应该出现超员，记录警告但继续处理其他课程
                                continue;
                            }
                        }
                        else
                        {
                            _logger.LogInformation($"课程 {courseId} 班级 {classId} 未超员，全部选中");
                            // 没有超员，将所有学生状态设为C
                            foreach (var student in studentsInClass)
                            {
                                student.Status = "C";
                                await _db.Updateable(student).ExecuteCommandAsync();
                                _logger.LogInformation($"学生 {student.StudentId} 被选中");
                            }
                        }

                        // 将状态为C的选课记录插入TAKES表
                        var confirmedStudents = studentsInClass.Where(s => s.Status == "C").ToList();
                        _logger.LogInformation($"课程 {courseId} 班级 {classId} 有 {confirmedStudents.Count} 名学生确认选课");

                        if (confirmedStudents.Any())
                        {
                            foreach (var student in confirmedStudents)
                            {
                                // 检查是否已存在记录
                                var existingRecord = await _db.Queryable<Takes>()
                                    .Where(t => t.StudentId == student.StudentId &&
                                               t.CourseId == student.CourseId &&
                                               t.ClassId == student.ClassId)
                                    .FirstAsync();

                                if (existingRecord == null)
                                {
                                    var takesRecord = new Takes
                                    {
                                        StudentId = student.StudentId,
                                        CourseId = student.CourseId,
                                        ClassId = student.ClassId,
                                        Semester = selection.Semester,
                                        Year = selection.Year,
                                        Grade = null,
                                        State = "正在修读",
                                        Paper = new byte[0]
                                    };
                                    await _db.Insertable(takesRecord).ExecuteCommandAsync();
                                    _logger.LogInformation($"学生 {student.StudentId} 的选课记录已添加到TAKES表");
                                }
                                else
                                {
                                    _logger.LogInformation($"学生 {student.StudentId} 的选课记录已存在，跳过添加");
                                }
                            }
                        }
                    }

                    // 标记选课时间段为已处理
                    selection.IsProcessed = "1";
                    await _db.Updateable(selection).ExecuteCommandAsync();
                    _logger.LogInformation($"选课时间段 {selectionId} 已标记为已处理");
                });

                if (!result.IsSuccess && result.ErrorException != null)
                {
                    _logger.LogError(result.ErrorException, "处理选课结果时发生事务错误");
                    throw result.ErrorException;
                }

                return result.IsSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"处理选课结果失败: {ex.Message}");
                return false;
            }
        }

        private async Task<AdminPublicSelectionDto> ConvertToAdminPublicSelectionDto(Selection selection)
        {
            var now = DateTime.Now;
            var isActive = now >= selection.BeginTime && now <= selection.EndTime;

            var dto = new AdminPublicSelectionDto
            {
                SelectionId = selection.SelectionId,
                Information = selection.Information,
                BeginTime = selection.BeginTime,
                EndTime = selection.EndTime,
                IsActive = isActive,
                Type = selection.Type,
                Semester = selection.Semester,
                Year = selection.Year
            };

            // 获取关联课程 - 只获取当前学年学期的课程
            var courses = await _db.Queryable<SelectionCourse>()
                .Where(sc => sc.SelectionId == selection.SelectionId)
                .InnerJoin<Course>((sc, c) => sc.CourseId == c.CourseId)
                .Select((sc, c) => new SelectionCourseDto
                {
                    CourseId = c.CourseId,
                    CourseName = c.Name,
                    Credits = c.Credits,
                    IsSelect = c.IsSelect.ToString()
                })
                .Distinct()
                .ToListAsync();

            dto.Courses = courses;

            // 获取关联专业
            var majors = await _db.Queryable<SelectionMajor>()
                .Where(sm => sm.SelectionId == selection.SelectionId)
                .InnerJoin<Major>((sm, m) => sm.MajorId == m.MajorId)
                .InnerJoin<Department>((sm, m, d) => m.DeptId == d.State)
                .Select((sm, m, d) => new SelectionMajorDto
                {
                    MajorId = m.MajorId,
                    MajorName = m.Name,
                    DepartmentName = d.Name
                })
                .ToListAsync();

            dto.Majors = majors;

            return dto;
        }

        private string GenerateSelectionId()
        {
            // 使用时间戳 + 随机数生成唯一ID
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            return $"SEL{timestamp}{random}";
        }

        public async Task<List<SelectionCourseDto>> GetAllCoursesAsync()
        {
            try
            {
                var courses = await _db.Queryable<Course>()
                    .Select(c => new SelectionCourseDto
                    {
                        CourseId = c.CourseId,
                        CourseName = c.Name,
                        Credits = c.Credits,
                        IsSelect = c.IsSelect.ToString()
                    })
                    .ToListAsync();
                return courses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取所有课程失败");
                throw;
            }
        }

        public async Task<List<SelectionMajorDto>> GetAllMajorsAsync()
        {
            try
            {
                var majors = await _db.Queryable<Major>()
                    .InnerJoin<Department>((m, d) => m.DeptId == d.State)
                    .Select((m, d) => new SelectionMajorDto
                    {
                        MajorId = m.MajorId,
                        MajorName = m.Name,
                        DepartmentName = d.Name
                    })
                    .ToListAsync();
                return majors;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取所有专业失败");
                throw;
            }
        }
    }
}