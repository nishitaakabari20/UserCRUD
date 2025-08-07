//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using User.Model.ResponseModel;

//namespace User.Service.Repository.Interface
//{
//    public  interface IUserGet
//    {
//        public List<UserResponseModel> GetAll();
//    }
//}

using User.Model.RequestModel;
using User.Model.ResponseModel;

namespace User.Service.Repository.Interface
{
    public interface IUserGet
    {
        List<UserResponseModel> GetAll();
        UserResponseModel GetBySID(string sid);
        bool Add(UserRequestModel model);
        bool Update(string sid, UserRequestModel model);
        bool SoftDelete(string sid);
        bool HardDelete(string sid);

        List<UserResponseModel> SearchAndPaginateUsers(string? name, int pageNumber, int pageSize);

        //List<UserResponseModel> SearchUser(string name);
    }
}
