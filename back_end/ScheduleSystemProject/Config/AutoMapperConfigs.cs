using AutoMapper;
using Model.Dto.User;
using Model.Entitys;
namespace WebAPI.Config
{

    public class AutoMapperConfigs : Profile
    {
        public AutoMapperConfigs()
        {
            CreateMap<UserAdd, Users>();
            CreateMap<UserEdit, Users>();
            CreateMap<Users, UserRes>(); 
        }
    }
}
