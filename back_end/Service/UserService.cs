using AutoMapper;
using Interface;
using Model;
using Model.Dto.Login;
using Model.Dto.User;
using Model.Entitys;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using AutoMapper.Configuration.Conventions;
using Microsoft.Extensions.Logging;

namespace Service
{
    public class UserService : IUserService
    {
        private ISqlSugarClient _db { get; set; }
        private readonly IMapper _mapper;

        public UserService(IMapper mapper, ISqlSugarClient db)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<UserRes> GetUser(LoginReq req)
        {
            // 从数据库获取用户信息
            var user = await _db.Queryable<Users>().Where(p => p.Id == req.Name).FirstAsync();

            if (user != null && PasswordHelper.VerifyPassword(req.Password, user.PasswordHash, user.Salt))
            {
                // 密码验证成功，映射到响应DTO
                return _mapper.Map<UserRes>(user);
            }

            return null; // 验证失败返回null
        }

        public async Task<List<Users>> GetAllUsers()
        {
            var users = await _db.Queryable<Users>().ToListAsync();
            return _mapper.Map<List<Users>>(users);
        }

        public async Task<bool> EditNickeNameOrPassword(string userId, PersonEdit req)
        {
            var info = await _db.Queryable<Users>().FirstAsync(p => p.Id == userId);
            if (info != null)
            {
                if (!string.IsNullOrEmpty(req.NickName))
                {
                    info.NickName = req.NickName;
                }

                if (!string.IsNullOrEmpty(req.Password))
                {
                    // 更新密码时生成新的盐值和哈希
                    string salt = PasswordHelper.GenerateSalt();
                    info.Salt = salt;
                    info.PasswordHash = PasswordHelper.HashPassword(req.Password, salt);
                }



                return await _db.Updateable(info).ExecuteCommandHasChangeAsync();
            }

            return false;
        }

        public async Task<bool> ForgetPassword(Forgetreq req)
        {
            var Info = await _db.Queryable<Users>().Where(p => p.Id == req.Id).FirstAsync();
            if(Info is  not null&&Info.Verification is not null)
            {
                long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (timestamp - Info.CreateTime >= 600 || req.VerificationCode != Info.Verification)
                {
                    return false;
                }
                else
                {
                    string salt = PasswordHelper.GenerateSalt();
                    string hash = PasswordHelper.HashPassword(req.NewPassWord, salt);
                    bool isSuccess = await _db.Updateable<Users>()
                            .SetColumns(u => u.PasswordHash == hash)
                            .SetColumns(u => u.Salt == salt)
                            .SetColumns(u=>u.Verification==null)
                            .SetColumns(u=>u.CreateTime==0)
                            .Where(u => u.Id == req.Id)
                            .ExecuteCommandAsync() > 0;
                    return isSuccess;
                }
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> GetVerification(VerificationReq req)
        {
            var info = await _db.Queryable<Users>().Where(p => p.Id == req.UserId).FirstAsync();
            if (info is not null)
            {
                string UserEmail = info.Email;
                if (UserEmail != req.Email)
                    return false;
                else
                {
                    int length = 6;
                    string AllowedChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
                    using (var rgn = RandomNumberGenerator.Create()) {
                        var data = new byte[length];
                        rgn.GetBytes(data);
                        var res= new StringBuilder(length);
                        foreach (byte b in data)
                        {
                    
                            int index = b % AllowedChars.Length;
                            res.Append(AllowedChars[index]);
                        }
                        long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                        bool isSuccess = await _db.Updateable<Users>()
                             .SetColumns(u => u.Verification == res.ToString()) 
                             .SetColumns(u=> u.CreateTime == timestamp)
                             .Where(u => u.Id == req.UserId) 
                             .ExecuteCommandAsync() > 0;
                       
                        if (isSuccess)
                        {
                            string fromAddress = "382819364@qq.com";
                            string authorizationCode = "vnzlmhxtukfucahf";
                            string toAddress = req.Email;
                            string subject = "密码找回验证";
                            string content = $"验证码为{res.ToString()},十分钟之内有效，请勿泄露";
                            try
                            {
                                // 创建邮件消息
                                using (var mail = new MailMessage(fromAddress, toAddress, subject, content))
                                {
                                    // 设置发件人显示名称
                                    mail.From = new MailAddress(fromAddress, "系统通知");

                                    // 配置SMTP客户端
                                    using (var smtpClient = new SmtpClient("smtp.qq.com", 587))
                                    {
                                        smtpClient.Credentials = new NetworkCredential(fromAddress, authorizationCode);
                                        smtpClient.EnableSsl = true; // 启用SSL加密
                                        smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;

                                        await smtpClient.SendMailAsync(mail);
                                        return true;
                                    }
                                }
                            }
                            catch (SmtpException ex)
                            {
                                // 记录SMTP相关错误
                                Console.WriteLine($"邮件发送失败: {ex.Message}，状态码: {ex.StatusCode}");
                                return false;
                            }
                            catch (Exception ex)
                            {
                                // 记录其他错误
                                Console.WriteLine($"发生错误: {ex.Message}");
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }

            }
            else
                return false;
        }

    }
}