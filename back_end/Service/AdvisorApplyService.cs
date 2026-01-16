using Interface;
using Model.Dto.AdvisorApply;
using Model.Entitys;
using SqlSugar;

namespace Service
{
    /// <summary>
    /// 导师申请服务实现
    /// </summary>
    public class AdvisorApplyService : IAdvisorApplyService
    {
        private readonly ISqlSugarClient _db;

        public AdvisorApplyService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取导师申请列表
        /// </summary>
        public async Task<List<AdvisorApplyRes>> GetAdvisorApplyListAsync(AdvisorApplyQueryReq req)
        {
            try
            {
                // 先查询申请记录，只查询当前导师的申请
                var applyQuery = _db.Queryable<InstructorApply>()
                    .Where(x => x.TeacherId.Trim() == req.TeacherId.Trim());
                
                // 根据状态筛选
                if (!string.IsNullOrEmpty(req.Status))
                {
                    applyQuery = applyQuery.Where(x => x.FinalDecision == req.Status);
                }

                var applies = await applyQuery.ToListAsync();
                
                if (!applies.Any())
                {
                    return new List<AdvisorApplyRes>();
                }

                // 查询当前导师信息
                var teacher = await _db.Queryable<Teacher>()
                    .Where(x => x.TeacherId.Trim() == req.TeacherId.Trim())
                    .FirstAsync();

                if (teacher == null)
                {
                    throw new Exception("教师信息不存在");
                }

                // 组合数据
                var result = new List<AdvisorApplyRes>();
                foreach (var apply in applies)
                {
                    result.Add(new AdvisorApplyRes
                    {
                        ApplyId = apply.ApplyId,
                        TeacherId = teacher.TeacherId,
                        TeacherName = teacher.TeacherName,
                        Information = apply.Information,
                        ApplyTime = apply.ApplyTime,
                        ReviewTime = apply.ReviewTime,
                        ReviewComments = apply.ReviewComments,
                        FinalDecision = apply.FinalDecision
                    });
                }

                // 按申请时间排序
                return result.OrderByDescending(x => x.ApplyTime).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"获取导师申请列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取下一个申请ID
        /// </summary>
        private string GetNextApplyId()
        {
            // 最简单的方案：使用GUID的前5位，确保在10字符限制内
            return $"INSAP{Guid.NewGuid().ToString("N").Substring(0, 5).ToUpper()}";
        }

        /// <summary>
        /// 提交导师申请
        /// </summary>
        public async Task<bool> SubmitAdvisorApplyAsync(AdvisorApplySubmitReq req)
        {
            try
            {
                // 检查是否已经申请过
                var existingApply = await _db.Queryable<InstructorApply>()
                    .Where(x => x.TeacherId.Trim() == req.TeacherId.Trim() && x.FinalDecision == "P")
                    .FirstAsync();

                if (existingApply != null)
                {
                    throw new Exception("您已有待审核的申请，请等待审核结果");
                }

                // 检查教师是否存在
                var teacher = await _db.Queryable<Teacher>()
                    .Where(x => x.TeacherId.Trim() == req.TeacherId.Trim())
                    .FirstAsync();

                if (teacher == null)
                {
                    throw new Exception("教师信息不存在");
                }

                // 获取下一个申请ID
                var nextApplyId = GetNextApplyId();

                // 创建新申请
                var apply = new InstructorApply
                {
                    ApplyId = nextApplyId,
                    TeacherId = req.TeacherId.Trim(),
                    Information = req.Information,
                    ApplyTime = DateTime.Now,
                    FinalDecision = "P" // 处理中
                };

                var result = await _db.Insertable(apply).ExecuteCommandAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"提交导师申请失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 撤回导师申请
        /// </summary>
        public async Task<bool> WithdrawAdvisorApplyAsync(string applyId)
        {
            try
            {
                var apply = await _db.Queryable<InstructorApply>()
                    .Where(x => x.ApplyId == applyId)
                    .FirstAsync();

                if (apply == null)
                {
                    throw new Exception("申请记录不存在");
                }

                if (apply.FinalDecision != "P")
                {
                    throw new Exception("只能撤回待审核的申请");
                }

                var result = await _db.Deleteable<InstructorApply>()
                    .Where(x => x.ApplyId == applyId)
                    .ExecuteCommandAsync();

                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"撤回导师申请失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 审核导师申请
        /// </summary>
        public async Task<bool> ReviewAdvisorApplyAsync(AdvisorApplyReviewReq req)
        {
            try
            {
                var apply = await _db.Queryable<InstructorApply>()
                    .Where(x => x.ApplyId == req.ApplyId)
                    .FirstAsync();

                if (apply == null)
                {
                    throw new Exception("申请记录不存在");
                }

                if (apply.FinalDecision != "P")
                {
                    throw new Exception("该申请已被审核，无法重复审核");
                }

                // 更新申请状态
                apply.FinalDecision = req.FinalDecision;
                apply.ReviewComments = req.ReviewComments;
                apply.ReviewTime = DateTime.Now;

                var result = await _db.Updateable(apply).ExecuteCommandAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"审核导师申请失败: {ex.Message}");
            }
        }
    }
}
