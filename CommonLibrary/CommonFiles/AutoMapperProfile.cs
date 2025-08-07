using AutoMapper;
using User.Model.Models.MySocialDB;
using User.Model.ResponseModel;
namespace Student_CRUD.Common
{
    

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<UserTable, UserResponseModel>();
        
        }
    }
}
