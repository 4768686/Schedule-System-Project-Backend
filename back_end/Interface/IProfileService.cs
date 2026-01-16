using Model.Dto.Profile;
using System.Threading.Tasks;

namespace Interface
{
    public interface IProfileService
    {
        /// <summary>
        /// 获取用户个人信息
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="userType">用户类型</param>
        /// <returns></returns>
        Task<ProfileDto> GetUserProfileAsync(string userId, string userType);

        Task<bool> SubmitUpdateApplyAsync(UpdateInformationApplyDto dto);

    }
}