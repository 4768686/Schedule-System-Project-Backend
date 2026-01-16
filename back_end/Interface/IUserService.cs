using Model.Dto.Login;
using Model.Dto.User;
using Model.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public interface IUserService
    {
        //登陆时获取用户信息
        Task<UserRes> GetUser(LoginReq req);
        Task<List<Users>> GetAllUsers();
        // 个人信息修改
        Task<bool> EditNickeNameOrPassword(string userId, PersonEdit req);

        Task<bool> ForgetPassword(Forgetreq req);

        Task<bool> GetVerification(VerificationReq req);
    }
}
