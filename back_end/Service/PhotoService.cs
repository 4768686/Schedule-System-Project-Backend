using Interface;
using Model.Dto.Photo;
using Model.Entitys;
using Model.Other;
using SqlSugar;
using System;
using System.Linq;

namespace Service
{
    public class PhotoService : IPhotoService
    {
        private readonly ISqlSugarClient _db;

        public PhotoService(ISqlSugarClient db)
        {
            _db = db;
        }

        /// <summary>
        /// 获取头像列表
        /// </summary>
        public async Task<ApiResult> GetPhotoListAsync(PhotoHandleSearchParams searchParams)
        {
            try
            {
                Console.WriteLine("=== 开始查询头像列表 ===");
                Console.WriteLine($"搜索参数: Id={searchParams.Id}, Type={searchParams.Type}");

                var query = _db.Queryable<Photos>();

                // 构建查询条件
                if (!string.IsNullOrEmpty(searchParams.Id))
                {
                    query = query.Where(p => p.Id.Contains(searchParams.Id));
                }

                if (!string.IsNullOrEmpty(searchParams.Type))
                {
                    query = query.Where(p => p.Type == searchParams.Type);
                }

                var photos = await query.ToListAsync();

                Console.WriteLine($"查询到 {photos.Count} 条记录");

                // 转换为 DTO（不包含图片数据，提高性能）
                var result = photos.Select(p => new PhotoHandleItem
                {
                    id = p.Id ?? "",
                    type = p.Type ?? "",
                    hasPhoto = p.Photo != null && p.Photo.Length > 0,
                    typeDisplay = GetTypeDisplay(p.Type ?? "")
                }).ToList();

                Console.WriteLine($"DTO转换结果数量: {result.Count}");
                if (result.Count > 0)
                {
                    var firstDto = result[0];
                    Console.WriteLine($"第一条DTO数据: id='{firstDto.id}', type='{firstDto.type}', hasPhoto={firstDto.hasPhoto}");
                }

                Console.WriteLine("=== 查询头像列表完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"查询头像列表异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"获取头像列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取头像详情（包含图片数据）
        /// </summary>
        public async Task<ApiResult> GetPhotoDetailAsync(string id)
        {
            try
            {
                Console.WriteLine($"=== 开始获取头像详情: {id} ===");

                if (string.IsNullOrEmpty(id))
                {
                    return ResultHelper.Error("头像ID不能为空");
                }

                var photo = await _db.Queryable<Photos>()
                                   .Where(p => p.Id == id)
                                   .FirstAsync();

                if (photo == null)
                {
                    Console.WriteLine($"未找到ID为 {id} 的头像");
                    return ResultHelper.Error("头像不存在");
                }

                var result = new PhotoDetailItem
                {
                    id = photo.Id ?? "",
                    type = photo.Type ?? "",
                    photoBase64 = photo.Photo != null && photo.Photo.Length > 0 
                        ? Convert.ToBase64String(photo.Photo) 
                        : null,
                    typeDisplay = GetTypeDisplay(photo.Type ?? "")
                };

                Console.WriteLine($"头像详情获取成功: id={result.id}, 有图片={result.photoBase64 != null}");
                Console.WriteLine("=== 获取头像详情完成 ===");
                return ResultHelper.Success(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取头像详情异常: {ex.Message}");
                return ResultHelper.Error($"获取头像详情失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 上传/更新头像
        /// </summary>
        public async Task<ApiResult> UploadPhotoAsync(PhotoUploadParams uploadParams)
        {
            try
            {
                Console.WriteLine($"=== 开始上传头像: {uploadParams.Id} ===");

                if (string.IsNullOrEmpty(uploadParams.Id))
                {
                    return ResultHelper.Error("ID不能为空");
                }

                if (string.IsNullOrEmpty(uploadParams.Type))
                {
                    return ResultHelper.Error("类型不能为空");
                }

                if (!IsValidType(uploadParams.Type))
                {
                    return ResultHelper.Error("类型必须是：学生、教师、其他");
                }

                // 转换Base64为字节数组
                byte[]? photoBytes = null;
                if (!string.IsNullOrEmpty(uploadParams.PhotoBase64))
                {
                    try
                    {
                        photoBytes = Convert.FromBase64String(uploadParams.PhotoBase64);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Base64转换失败: {ex.Message}");
                        return ResultHelper.Error("图片格式错误");
                    }
                }

                // 检查是否已存在
                var existingPhoto = await _db.Queryable<Photos>()
                                            .Where(p => p.Id == uploadParams.Id)
                                            .FirstAsync();

                if (existingPhoto != null)
                {
                    // 更新现有头像
                    existingPhoto.Type = uploadParams.Type;
                    existingPhoto.Photo = photoBytes;

                    var updateResult = await _db.Updateable(existingPhoto).ExecuteCommandAsync();
                    Console.WriteLine($"更新头像结果: 影响行数={updateResult}");
                    
                    if (updateResult > 0)
                    {
                        Console.WriteLine("=== 头像更新成功 ===");
                        return ResultHelper.Success("头像更新成功");
                    }
                    else
                    {
                        return ResultHelper.Error("头像更新失败");
                    }
                }
                else
                {
                    // 插入新头像
                    var newPhoto = new Photos
                    {
                        Id = uploadParams.Id,
                        Type = uploadParams.Type,
                        Photo = photoBytes
                    };

                    var insertResult = await _db.Insertable(newPhoto).ExecuteCommandAsync();
                    Console.WriteLine($"插入头像结果: 影响行数={insertResult}");
                    
                    if (insertResult > 0)
                    {
                        Console.WriteLine("=== 头像上传成功 ===");
                        return ResultHelper.Success("头像上传成功");
                    }
                    else
                    {
                        return ResultHelper.Error("头像上传失败");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"上传头像异常: {ex.Message}");
                Console.WriteLine($"异常堆栈: {ex.StackTrace}");
                return ResultHelper.Error($"上传头像失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量删除头像
        /// </summary>
        public async Task<ApiResult> BatchDeleteAsync(List<string> ids)
        {
            try
            {
                Console.WriteLine($"=== 开始批量删除头像: {string.Join(",", ids)} ===");

                if (ids == null || ids.Count == 0)
                {
                    return ResultHelper.Error("请选择要删除的头像");
                }

                var deleteResult = await _db.Deleteable<Photos>()
                                           .Where(p => ids.Contains(p.Id))
                                           .ExecuteCommandAsync();

                Console.WriteLine($"批量删除结果: 影响行数={deleteResult}");

                if (deleteResult > 0)
                {
                    Console.WriteLine("=== 批量删除头像成功 ===");
                    return ResultHelper.Success($"成功删除 {deleteResult} 个头像");
                }
                else
                {
                    return ResultHelper.Error("删除失败，未找到指定的头像");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"批量删除头像异常: {ex.Message}");
                return ResultHelper.Error($"批量删除失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 删除单个头像
        /// </summary>
        public async Task<ApiResult> DeleteAsync(string id)
        {
            try
            {
                Console.WriteLine($"=== 开始删除头像: {id} ===");

                if (string.IsNullOrEmpty(id))
                {
                    return ResultHelper.Error("头像ID不能为空");
                }

                var deleteResult = await _db.Deleteable<Photos>()
                                           .Where(p => p.Id == id)
                                           .ExecuteCommandAsync();

                Console.WriteLine($"删除结果: 影响行数={deleteResult}");

                if (deleteResult > 0)
                {
                    Console.WriteLine("=== 删除头像成功 ===");
                    return ResultHelper.Success("删除成功");
                }
                else
                {
                    return ResultHelper.Error("删除失败，头像不存在");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"删除头像异常: {ex.Message}");
                return ResultHelper.Error($"删除失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从更新申请的头像数据更新到PHOTOS表（审核通过时调用）
        /// </summary>
        public async Task<ApiResult> UpdatePhotoFromApplyAsync(string applicantId, string applicantType, string? newPhotoBase64)
        {
            try
            {
                Console.WriteLine($"=== 开始从申请更新头像到PHOTOS表: {applicantId} ===");

                if (string.IsNullOrEmpty(applicantId))
                {
                    return ResultHelper.Error("申请人ID不能为空");
                }

                if (string.IsNullOrEmpty(applicantType))
                {
                    return ResultHelper.Error("申请人类型不能为空");
                }

                // 转换Base64为字节数组
                byte[]? photoBytes = null;
                if (!string.IsNullOrEmpty(newPhotoBase64))
                {
                    try
                    {
                        photoBytes = Convert.FromBase64String(newPhotoBase64);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Base64转换失败: {ex.Message}");
                        return ResultHelper.Error("头像数据格式错误");
                    }
                }

                // 检查PHOTOS表中是否已存在该用户的头像
                var existingPhoto = await _db.Queryable<Photos>()
                                            .Where(p => p.Id == applicantId)
                                            .FirstAsync();

                if (existingPhoto != null)
                {
                    // 更新现有头像
                    existingPhoto.Type = applicantType;
                    existingPhoto.Photo = photoBytes;

                    var updateResult = await _db.Updateable(existingPhoto).ExecuteCommandAsync();
                    Console.WriteLine($"更新PHOTOS表结果: 影响行数={updateResult}");
                    
                    if (updateResult > 0)
                    {
                        Console.WriteLine("=== 从申请更新头像成功 ===");
                        return ResultHelper.Success("头像更新成功");
                    }
                    else
                    {
                        return ResultHelper.Error("头像更新失败");
                    }
                }
                else
                {
                    // 插入新头像记录
                    var newPhoto = new Photos
                    {
                        Id = applicantId,
                        Type = applicantType,
                        Photo = photoBytes
                    };

                    var insertResult = await _db.Insertable(newPhoto).ExecuteCommandAsync();
                    Console.WriteLine($"插入PHOTOS表结果: 影响行数={insertResult}");
                    
                    if (insertResult > 0)
                    {
                        Console.WriteLine("=== 从申请插入头像成功 ===");
                        return ResultHelper.Success("头像插入成功");
                    }
                    else
                    {
                        return ResultHelper.Error("头像插入失败");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"从申请更新头像到PHOTOS表异常: {ex.Message}");
                return ResultHelper.Error($"更新头像失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清空PHOTOS表中的头像数据（审核不通过时调用）
        /// </summary>
        public async Task<ApiResult> ClearPhotoAsync(string applicantId)
        {
            try
            {
                Console.WriteLine($"=== 开始清空PHOTOS表头像: {applicantId} ===");

                if (string.IsNullOrEmpty(applicantId))
                {
                    return ResultHelper.Error("申请人ID不能为空");
                }

                // 查找现有头像记录
                var existingPhoto = await _db.Queryable<Photos>()
                                            .Where(p => p.Id == applicantId)
                                            .FirstAsync();

                if (existingPhoto != null)
                {
                    // 将头像数据置为null
                    existingPhoto.Photo = null;

                    var updateResult = await _db.Updateable(existingPhoto).ExecuteCommandAsync();
                    Console.WriteLine($"清空PHOTOS表头像结果: 影响行数={updateResult}");
                    
                    if (updateResult > 0)
                    {
                        Console.WriteLine("=== 清空头像成功 ===");
                        return ResultHelper.Success("头像清空成功");
                    }
                    else
                    {
                        return ResultHelper.Error("头像清空失败");
                    }
                }
                else
                {
                    Console.WriteLine($"PHOTOS表中不存在ID为 {applicantId} 的记录");
                    return ResultHelper.Success("用户头像记录不存在，无需清空");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"清空PHOTOS表头像异常: {ex.Message}");
                return ResultHelper.Error($"清空头像失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取类型显示文本
        /// </summary>
        private string GetTypeDisplay(string type)
        {
            return type switch
            {
                "学生" => "学生",
                "教师" => "教师",
                "其他" => "其他",
                _ => "未知"
            };
        }

        /// <summary>
        /// 验证类型是否有效
        /// </summary>
        private bool IsValidType(string type)
        {
            return type == "学生" || type == "教师" || type == "其他";
        }
    }
}