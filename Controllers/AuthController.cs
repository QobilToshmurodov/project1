using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Project1.Models;
using Project1.Services;
using Project1.Servises;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Project1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
  
        private readonly UserService _userService;
        private readonly JwtService _jwtService;

        public AuthController(UserService userService, JwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UsersModel user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var registeredUser = await _userService.Register(user);
            return Ok(new { registeredUser.Id, registeredUser.UserName });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto user)
        {
            var authenticatedUser = await _userService.Authenticate(user.UserName, user.Password);
            if (authenticatedUser == null)
                return Unauthorized("Username yoki parol noto‘g‘ri");

            var token = _jwtService.GenerateToken(authenticatedUser);

            return Ok(new
            {
                token,
                username = authenticatedUser.UserName,
                role = authenticatedUser.RoleId
            });
        }

    }
}
