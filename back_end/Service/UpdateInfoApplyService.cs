using Interface;
using Model.Dto.UpdateInformationApply;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System;
using System.Linq;

namespace Service
{
    public class UpdateInfoApplyService : IUpdateInfoApplyService
    {
        private readonly ISqlSugarClient _db;
        private readonly IPhotoService _photoService;

        public UpdateInfoApplyService(ISqlSugarClient db, IPhotoService photoService)
        {
            _db = db;
            _photoService = photoService;
        }

        /// <summary>
        /// 获取头像审批申请列表（只显示有头像的申请）
        /// </summary>
        public async Task<ApiResult> GetUpdateInfoApplyListAsync(UpdateInfoApplySearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== 开始查询头像审批申请列表 ===");
                Console.WriteLine($"数据库连接状态: {(_db != null ? "已连接" : "未连接")}");
                
                // 先测试基本连接
                try
                {
                    var connectionTest = await _db.Ado.GetIntAsync("SELECT 1 FROM DUAL");
                    Console.WriteLine($"数据库连接测试: 成功, 返回值={connectionTest}");
                }
                catch (Exception connEx)
                {
                    Console.WriteLine($"数据库连接测试失败: {connEx.Message}");
                    return ResultHelper.Error($"数据库连接失败: {connEx.Message}");
                }
                
                var query = _db.Queryable<UpdateInformationApply>()
                              .Where(u => u.NewPhoto != null); // 只查询有头像的申请
                              
                Console.WriteLine($"生成的SQL查询: {query.ToSqlString()}");

                // 构建查询条件
                if (!string.IsNullOrEmpty(searchParams.ApplicantId))
                {
                    query = query.Where(u => u.ApplicantId.Contains(searchParams.ApplicantId));
                }

                if (!string.IsNullOrEmpty(searchParams.ApplicantType))
                {
                    query = query.Where(u => u.ApplicantType == searchParams.ApplicantType);
                }

                if (!string.IsNullOrEmpty(searchParams.FinalDecision))
                {
                    query = query.Where(u => u.FinalDecision == searchParams.FinalDecision);
                }

                if (searchParams.ApplyTimeStart.HasValue)
                {
                    query = query.Where(u => u.ApplyTime >= searchParams.ApplyTimeStart.Value);
                }

                if (searchParams.ApplyTimeEnd.HasValue)
                {
                    query = query.Where(u => u.ApplyTime <= searchParams.ApplyTimeEnd.Value);
                }

                var applies = await query.OrderByDescending(u => u.ApplyTime).ToListAsync();

                Console.WriteLine($"查询到 {applies.Count} 条申请记录");
                
                if (applies.Count > 0)
                {
                    var firstApply = applies[0];
                    Console.WriteLine($"第一条记录详情: ApplyId={firstApply.ApplyId}, ApplicantId={firstApply.ApplicantId}, HasPhoto={firstApply.NewPhoto != null}");
                }
                else
                {
                    Console.WriteLine("未找到任何有头像的申请记录，请检查数据库中是否有测试数据");
                    
                    // 查询总记录数
                    var totalCount = await _db.Queryable<UpdateInformationApply>().CountAsync();
                    Console.WriteLine($"数据库中总申请记录数: {totalCount}");
                    
                    var withPhotoCount = await _db.Queryable<UpdateInformationApply>().Where(u => u.NewPhoto != null).CountAsync();
                    Console.WriteLine($"其中有头像的记录数: {withPhotoCount}");
                }

                // 转换为 DTO（专注于头像审批）
                var result = applies.Select(a => new UpdateInfoApplyItem
                {
                    ApplyId = a.ApplyId,
                    ApplicantId = a.ApplicantId,
                    ApplicantType = a.ApplicantType,
                    ApplyTime = a.ApplyTime,
                    Information = a.Information,
                    HasNewProfile = !string.IsNullOrEmpty(a.NewProfile),
                    HasNewPhoto = a.NewPhoto != null && a.NewPhoto.Length > 0,
                    ReviewTime = a.ReviewTime,
                    ReviewComments = a.ReviewComments,
                    FinalDecision = a.FinalDecision,
                    FinalDecisionDisplay = GetFinalDecisionDisplay(a.FinalDecision),
                    ApplicantTypeDisplay = GetApplicantTypeDisplay(a.ApplicantType)
                }).ToList();

                Console.WriteLine("=== 查询头像审批申请列表完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询头像审批申请列表异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"内部异常: {ex.InnerException.Message}");
                }
                return ResultHelper.Error($"获取申请列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取更新信息申请详情
        /// </summary>
        public async Task<ApiResult> GetUpdateInfoApplyDetailAsync(string applyId)
        {
            try
            {
                Console.WriteLine($"=== 开始获取申请详情: {applyId} ===");

                if (string.IsNullOrEmpty(applyId))
                {
                    return ResultHelper.Error("申请ID不能为空");
                }

                var apply = await _db.Queryable<UpdateInformationApply>()
                                   .Where(u => u.ApplyId == applyId)
                                   .FirstAsync();

                if (apply == null)
                {
                    Console.WriteLine($"未找到ID为 {applyId} 的申请");
                    return ResultHelper.Error("申请不存在");
                }

                var result = new UpdateInfoApplyDetail
                {
                    ApplyId = apply.ApplyId,
                    ApplicantId = apply.ApplicantId,
                    ApplicantType = apply.ApplicantType,
                    ApplyTime = apply.ApplyTime,
                    Information = apply.Information,
                    NewProfile = apply.NewProfile,
                    NewPhotoBase64 = apply.NewPhoto != null && apply.NewPhoto.Length > 0 
                        ? Convert.ToBase64String(apply.NewPhoto) 
                        : null,
                    ReviewTime = apply.ReviewTime,
                    ReviewComments = apply.ReviewComments,
                    FinalDecision = apply.FinalDecision,
                    FinalDecisionDisplay = GetFinalDecisionDisplay(apply.FinalDecision),
                    ApplicantTypeDisplay = GetApplicantTypeDisplay(apply.ApplicantType)
                };

                Console.WriteLine("=== 获取申请详情完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取申请详情异常: {ex.Message}");
                return ResultHelper.Error($"获取申请详情失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 创建头像审批申请
        /// </summary>
        public async Task<ApiResult> CreatePhotoApplyAsync(CreatePhotoApplyParams createParams)
        {
            try
            {
                Console.WriteLine($"=== 开始创建头像审批申请: {createParams.ApplicantId} ===");

                if (string.IsNullOrEmpty(createParams.ApplicantId))
                {
                    return ResultHelper.Error("申请人ID不能为空");
                }

                if (string.IsNullOrEmpty(createParams.ApplicantType))
                {
                    return ResultHelper.Error("申请人类型不能为空");
                }

                if (!IsValidApplicantType(createParams.ApplicantType))
                {
                    return ResultHelper.Error("申请人类型必须是：学生、教师");
                }

                if (string.IsNullOrEmpty(createParams.Information))
                {
                    return ResultHelper.Error("申请原因不能为空");
                }

                if (string.IsNullOrEmpty(createParams.NewPhotoBase64))
                {
                    return ResultHelper.Error("头像数据不能为空");
                }

                // 转换Base64为字节数组
                byte[] photoBytes;
                try
                {
                    photoBytes = Convert.FromBase64String(createParams.NewPhotoBase64);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Base64转换失败: {ex.Message}");
                    return ResultHelper.Error("头像数据格式错误");
                }

                // 生成申请ID
                string applyId = GenerateApplyId();

                var newApply = new UpdateInformationApply
                {
                    ApplyId = applyId,
                    ApplicantId = createParams.ApplicantId,
                    ApplicantType = createParams.ApplicantType,
                    ApplyTime = DateTime.Now,
                    Information = createParams.Information,
                    NewProfile = null, // 头像申请不包含简介
                    NewPhoto = photoBytes,
                    FinalDecision = "P" // 默认处理中
                };

                var result = await _db.Insertable(newApply).ExecuteCommandAsync();

                if (result > 0)
                {
                    Console.WriteLine("=== 创建头像审批申请成功 ===");
                    return ResultHelper.Success(new { ApplyId = applyId, Message = "申请创建成功" });
                }
                else
                {
                    return ResultHelper.Error("申请创建失败");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"创建头像审批申请异常: {ex.Message}");
                return ResultHelper.Error($"创建申请失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 审核更新信息申请
        /// </summary>
        public async Task<ApiResult> ReviewUpdateInfoApplyAsync(ReviewUpdateInfoApplyParams reviewParams)
        {
            try
            {
                Console.WriteLine($"=== 开始审核申请: {reviewParams.ApplyId} ===");

                if (string.IsNullOrEmpty(reviewParams.ApplyId))
                {
                    return ResultHelper.Error("申请ID不能为空");
                }

                if (string.IsNullOrEmpty(reviewParams.FinalDecision))
                {
                    return ResultHelper.Error("审核决定不能为空");
                }

                if (reviewParams.FinalDecision != "Y" && reviewParams.FinalDecision != "N")
                {
                    return ResultHelper.Error("审核决定必须是：Y（同意）或 N（拒绝）");
                }

                // 查找申请记录
                var apply = await _db.Queryable<UpdateInformationApply>()
                                   .Where(u => u.ApplyId == reviewParams.ApplyId)
                                   .FirstAsync();

                if (apply == null)
                {
                    return ResultHelper.Error("申请不存在");
                }

                if (apply.FinalDecision != "P")
                {
                    return ResultHelper.Error("该申请已被审核，无法重复审核");
                }

                // 更新申请状态
                var updateResult = await _db.Updateable<UpdateInformationApply>()
                    .SetColumns(u => new UpdateInformationApply
                    {
                        FinalDecision = reviewParams.FinalDecision,
                        ReviewTime = DateTime.Now,
                        ReviewComments = reviewParams.ReviewComments
                    })
                    .Where(u => u.ApplyId == reviewParams.ApplyId)
                    .ExecuteCommandAsync();

                if (updateResult <= 0)
                {
                    return ResultHelper.Error("更新申请状态失败");
                }

                // 根据审核结果处理头像
                if (reviewParams.FinalDecision == "Y")
                {
                    // 审核通过，更新PHOTOS表
                    if (apply.NewPhoto != null && apply.NewPhoto.Length > 0)
                    {
                        // 将BLOB数据转换为Base64用于传递给PhotoService
                        string photoBase64 = Convert.ToBase64String(apply.NewPhoto);
                        var updatePhotoResult = await _photoService.UpdatePhotoFromApplyAsync(
                            apply.ApplicantId, apply.ApplicantType, photoBase64);
                        
                        if (!updatePhotoResult.IsSuccess)
                        {
                            Console.WriteLine($"更新PHOTOS表失败: {updatePhotoResult.Msg}");
                            // 记录错误但继续执行，因为审核状态已成功更新
                        }
                        else
                        {
                            Console.WriteLine("成功更新PHOTOS表");
                        }
                    }
                }
                // 审核拒绝时不修改PHOTOS表，保持原有头像不变

                Console.WriteLine("=== 审核申请成功 ===");
                return ResultHelper.Success($"审核{(reviewParams.FinalDecision == "Y" ? "通过" : "拒绝")}成功");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"审核申请异常: {ex.Message}");
                return ResultHelper.Error($"审核申请失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量审核更新信息申请
        /// </summary>
        public async Task<ApiResult> BatchReviewUpdateInfoApplyAsync(BatchReviewUpdateInfoApplyParams batchReviewParams)
        {
            try
            {
                Console.WriteLine($"=== 开始批量审核申请: {string.Join(",", batchReviewParams.ApplyIds)} ===");

                if (batchReviewParams.ApplyIds == null || batchReviewParams.ApplyIds.Count == 0)
                {
                    return ResultHelper.Error("请选择要审核的申请");
                }

                if (string.IsNullOrEmpty(batchReviewParams.FinalDecision))
                {
                    return ResultHelper.Error("审核决定不能为空");
                }

                if (batchReviewParams.FinalDecision != "Y" && batchReviewParams.FinalDecision != "N")
                {
                    return ResultHelper.Error("审核决定必须是：Y（同意）或 N（拒绝）");
                }

                int successCount = 0;
                var errors = new List<string>();

                foreach (var applyId in batchReviewParams.ApplyIds)
                {
                    var reviewParams = new ReviewUpdateInfoApplyParams
                    {
                        ApplyId = applyId,
                        ReviewComments = batchReviewParams.ReviewComments,
                        FinalDecision = batchReviewParams.FinalDecision
                    };

                    var result = await ReviewUpdateInfoApplyAsync(reviewParams);
                    if (result.IsSuccess)
                    {
                        successCount++;
                    }
                    else
                    {
                        errors.Add($"申请ID {applyId}: {result.Msg}");
                    }
                }

                Console.WriteLine("=== 批量审核申请完成 ===");

                if (errors.Count == 0)
                {
                    return ResultHelper.Success($"成功{(batchReviewParams.FinalDecision == "Y" ? "通过" : "拒绝")} {successCount} 个头像申请");
                }
                else if (successCount > 0)
                {
                    return ResultHelper.Success($"成功处理 {successCount} 个头像申请，{errors.Count} 个申请处理失败：{string.Join("; ", errors)}");
                }
                else
                {
                    return ResultHelper.Error($"批量审核失败：{string.Join("; ", errors)}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量审核申请异常: {ex.Message}");
                return ResultHelper.Error($"批量审核失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 删除更新信息申请
        /// </summary>
        public async Task<ApiResult> DeleteUpdateInfoApplyAsync(string applyId)
        {
            try
            {
                Console.WriteLine($"=== 开始删除申请: {applyId} ===");

                if (string.IsNullOrEmpty(applyId))
                {
                    return ResultHelper.Error("申请ID不能为空");
                }

                var deleteResult = await _db.Deleteable<UpdateInformationApply>()
                                           .Where(u => u.ApplyId == applyId)
                                           .ExecuteCommandAsync();

                if (deleteResult > 0)
                {
                    Console.WriteLine("=== 删除申请成功 ===");
                    return ResultHelper.Success("删除成功");
                }
                else
                {
                    return ResultHelper.Error("删除失败，申请不存在");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"删除申请异常: {ex.Message}");
                return ResultHelper.Error($"删除失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量删除更新信息申请
        /// </summary>
        public async Task<ApiResult> BatchDeleteUpdateInfoApplyAsync(List<string> applyIds)
        {
            try
            {
                Console.WriteLine($"=== 开始批量删除申请: {string.Join(",", applyIds)} ===");

                if (applyIds == null || applyIds.Count == 0)
                {
                    return ResultHelper.Error("请选择要删除的申请");
                }

                var deleteResult = await _db.Deleteable<UpdateInformationApply>()
                                           .Where(u => applyIds.Contains(u.ApplyId))
                                           .ExecuteCommandAsync();

                if (deleteResult > 0)
                {
                    Console.WriteLine("=== 批量删除申请成功 ===");
                    return ResultHelper.Success($"成功删除 {deleteResult} 个申请");
                }
                else
                {
                    return ResultHelper.Error("删除失败，未找到指定的申请");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量删除申请异常: {ex.Message}");
                return ResultHelper.Error($"批量删除失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 生成申请ID
        /// </summary>
        private string GenerateApplyId()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(1000, 9999);
        }

        /// <summary>
        /// 获取最终决定显示文本
        /// </summary>
        private string GetFinalDecisionDisplay(string finalDecision)
        {
            return finalDecision switch
            {
                "Y" => "已同意",
                "N" => "已拒绝",
                "P" => "处理中",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取申请人类型显示文本
        /// </summary>
        private string GetApplicantTypeDisplay(string applicantType)
        {
            return applicantType switch
            {
                "学生" => "学生",
                "教师" => "教师",
                _ => "未知"
            };
        }

        /// <summary>
        /// 验证申请人类型是否有效
        /// </summary>
        private bool IsValidApplicantType(string applicantType)
        {
            return applicantType == "学生" || applicantType == "教师";
        }
    }
}