using AutoMapper;
using System.Runtime.InteropServices;
using User.Model.Models.MySocialDB;
using User.Model.RequestModel;
using User.Model.ResponseModel;
using User.Service.Repository.Interface;

namespace User.Service.Repository.Implementation
{
    public class UserGet : IUserGet
    {
        private  MySocialAppDBContext _context;
        private readonly IMapper _mapper;


        public UserGet(MySocialAppDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public List<UserResponseModel> SearchAndPaginateUsers(string? name, int pageNumber, int pageSize)
        {
            var act = _context.UserTables.Where(u => u.status == 1);

            if (!string.IsNullOrEmpty(name))
            {
                act = act.Where(u => u.UserName.Contains(name));
            }

            var paginated = act.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            var result = _mapper.Map<List<UserResponseModel>>(paginated);
            return result;
        }
        //public List<UserResponseModel> PagginateUser(int page, int pageSize) {
        //    var pagedData =  _context.UserTables
        //       .Skip((filter.page) * filter.pageSize)
        //       .Take(filter.pageSize)
        //       .ToList();
        //}



        //public List<UserResponseModel> SearchAndPaginateUsers(string? username, int pageNumber, int pageSize)
        //{
        //    var query = _context.UserTables
        //        .Where(u => u.status != 3); 

        //    if (!string.IsNullOrWhiteSpace(username))
        //    {
        //        query = query.Where(u => u.UserName.ToLower().Contains(username.ToLower()));
        //    }

        //    int skip = (pageNumber - 1) * pageSize;

        //    return query
        //        .Skip(skip)
        //        .Take(pageSize)
        //        .Select(u => new UserResponseModel
        //        {
        //            UserSID = u.UserSID,
        //            UserName = u.UserName,
        //            Email = u.Email,
        //            PhoneNumber = u.PhoneNumber,
        //            Age = u.Age ?? 0,
        //            status = u.status ?? 1
        //        })
        //        .ToList();
        //}




        public List<UserResponseModel> GetAll()
        {
            return _context.UserTables.Where(u => u.status != 3).Select(u => new UserResponseModel
            {
                UserSID = u.UserSID,
                UserName = u.UserName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Age = u.Age ?? 0,
                status=u.status??1,
                CreatedAt = u.CreatedAt,
                ModifiedAt =u.ModifiedAt

            }).ToList();
        }

        public UserResponseModel GetBySID(string sid)
        {
            var user = _context.UserTables.FirstOrDefault(u => u.UserSID == sid);
            if (user == null) return null;

            return new UserResponseModel
            {
                UserSID = user.UserSID,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Age = user.Age ?? 0,
                CreatedAt = user.CreatedAt,
                ModifiedAt = user.ModifiedAt

            };
        }

        public bool Add(UserRequestModel model)
        {
            var newUser = new UserTable
            {
                UserSID = "User" + Guid.NewGuid().ToString(),
                UserName = model.UserName,
                Password = model.Password,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Age = model.Age,
                CreatedAt = model.CreatedAt,
                ModifiedAt =model.ModifiedAt
            };

            _context.UserTables.Add(newUser);
            _context.SaveChanges();
            return true;
        }

        public bool Update(string sid, UserRequestModel model)
        {
            var user = _context.UserTables.FirstOrDefault(u => u.UserSID == sid);
            if (user == null) return false;

            user.UserName = model.UserName;
            user.Password = model.Password;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.Age = model.Age;

            _context.SaveChanges();
            return true;
        }

        public bool HardDelete(string sid)
        {
            var user = _context.UserTables.FirstOrDefault(u => u.UserSID == sid);

            if (user == null) return false;

            _context.UserTables.Remove(user);
            _context.SaveChanges();
            return true;
        }
        public bool SoftDelete(string sid)
        {
            var user = _context.UserTables.FirstOrDefault(u => u.UserSID == sid);

            if (user == null) return false;

            user.status = 3;
            _context.SaveChanges();
            return true;
        }
    }
}
