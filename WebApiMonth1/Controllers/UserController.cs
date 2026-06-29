using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebApiMonth1.DTOs;
using WebApiMonth1.Models;
using WebApiMonth1.Repositories.Users;

namespace WebApiMonth1.Controllers
{
    

    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtService _jwtService;
        private readonly IWebHostEnvironment _env;
        public UserController(IUserRepository userRepository, JwtService jwtService, IWebHostEnvironment env)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _env = env;
        }

        [HttpGet("profile")]
        public IActionResult Get()
        {
            var token = Request.Cookies["jwt"];
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { Message = "not logged in", Reason = "missing jwt cookie" });

            var principal = _jwtService.VerifyToken(token);

            if (principal == null)
                return Unauthorized(new { Message = "not logged in", Reason = "invalid or expired token" });

            var userId = principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { Message = "not logged in", Reason = "token has no user id (sub) claim" });

            var user = _userRepository.GetUserById(int.Parse(userId!));
            return Ok(user);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var result = _userRepository.LoginUser(dto.UserName, dto.Password);
            var token = _jwtService.GenerateToken(result.Id.ToString(), result.Name);
            Response.Cookies.Append("jwt", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = _env.IsEnvironment("Production"),
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddMinutes(15)
            });

            return Ok(new { user = result, token });
        }

        [HttpPost("register")]
        public User Register([FromBody] RegisterDto dto)
        {
            var result = _userRepository.RegisterUser(dto.Email, dto.Name, dto.UserName, dto.Password);
            Response.StatusCode = 201;
            var user = _userRepository.GetUserByEmail(dto.Email);
            return user;
        }
        
    }
}
