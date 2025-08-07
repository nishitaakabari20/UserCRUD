using Microsoft.AspNetCore.Mvc;
using Student_CRUD.Common;
using User.Model.Models.MySocialDB;
using User.Model.RequestModel;
using User.Service.Repository.Interface;

namespace Student_CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private  IUserGet _userService;
        private readonly ILogger<UserController> _logger;


        public UserController(IUserGet userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet("log")]
        public IActionResult LogTest()
        {
            _logger.LogInformation("LogTest endpoint called.");
            return Ok("Logging with Serilog successful.");
        }

        [HttpGet("log/{id}")]
        public IActionResult GetUser(string id)
        {
            try
            {
                var user = _userService.GetBySID(id);
                if (user == null)
                    return NotFound("User not found");

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching user.");
                return StatusCode(500, "Internal server error");
            }
        }


        [HttpGet("pagedAndSearch")]
        public IActionResult GetPaginatedUsers([FromQuery] string? name, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 5)
        {
            var users = _userService.SearchAndPaginateUsers(name, pageNumber, pageSize);
            return Ok(users);
        }

        //[HttpGet]
        //[Route("search/{name}")]
        //public IActionResult Search(string name)
        //{
        //    var users = _userService.SearchUser(name);
        //    return Ok(users); 
        //}



        [HttpGet]
        //public IActionResult GetAll() => Ok(_userService.GetAll());
        public IActionResult GetAll()
        {
            return Ok(_userService.GetAll());
        }

        [HttpGet("{sid}")]
        public IActionResult GetById(string sid)
        {
            var user = _userService.GetBySID(sid);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public IActionResult AddUser([FromBody] UserRequestModel model)
        {
            var result = _userService.Add(model);
            return result ? Ok("User added successfully") : BadRequest("Failed to add user");
        }

        [HttpPut("{sid}")]
        public IActionResult UpdateUser(string sid, [FromBody] UserRequestModel model)
        {
            var result = _userService.Update(sid, model);
            return result ? Ok("User updated successfully") : NotFound("User not found");
        }

        [HttpDelete("{sid}")]
        public IActionResult DeleteUser(string sid)
        {
            var result = _userService.SoftDelete(sid);
            return result ? Ok("User deleted successfully") : NotFound("User not found");
        }

        
    }
}
