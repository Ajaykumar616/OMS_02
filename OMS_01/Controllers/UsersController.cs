using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        public UsersController(IUserRepository userRepo)
        { 
            _userRepo = userRepo;
        }
        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        { 
           
            _userRepo.CreateUser(user); 
            return Ok("User created successfully"); 
        }
        [HttpGet("{id}")] 
        public IActionResult GetUser(long id)
        { 
            var user = _userRepo.GetUserById(id); 
            if (user == null) 
                return NotFound("User not found");
            return Ok(user);
        }
        [HttpGet("by-username/{username}")] 
        public IActionResult GetUserByUsername(string username) 
        { 
            var user = _userRepo.GetUserByUsername(username);
            if (user == null) 
                return NotFound("User not found"); 
            return Ok(user); 
        }

    }
}
