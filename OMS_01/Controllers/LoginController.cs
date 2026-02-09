using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OMS_01.Data.Interface;
using OMS_01.Models;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace OMS_01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;
        public LoginController(IUserRepository userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }
        [HttpPost]
        public IActionResult Login([FromBody] Login request)
        {


            var user = _userRepo.GetUserByUsername(request.Username);
            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            // Fetch roles from repository
            var roles = _userRepo.GetUserRoles(user.UserId);
            var token = GenerateJwtToken(user,roles);
            return Ok(new { token, userId = user.UserId, roles });
        }
        private bool VerifyPassword(string plainPassword, string hashedPassword)
        { 
            return plainPassword == hashedPassword; 
        }
        private string GenerateJwtToken(User user, List<string> roles) 
        { 
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim> 
            {
              new Claim("UserId", user.UserId.ToString()),
               new Claim(JwtRegisteredClaimNames.UniqueName, user.Username)
            };
            foreach (var role in roles) 
            { 
                claims.Add(new Claim(ClaimTypes.Role, role)); 
            }

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Issuer"],
                claims: claims, 
                expires: DateTime.Now.AddHours(1), 
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token); 
        }
    }
}
