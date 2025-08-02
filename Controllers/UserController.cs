using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project1.Models;
using Project1.Services;
using Project1.Servises;

namespace Project1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {

        private readonly UserService _userService;

        private readonly WebSocketService _webSocketService;

        public UserController(UserService userService, WebSocketService webSocketService)
        {
            _userService = userService;
            _webSocketService = webSocketService;
        }

        [HttpGet("all")]
        [Authorize(Roles = "1")] // faqat Admin
        public async Task<IEnumerable<UsersModel>> GetAll()
        {
            return await _userService.GetAllUsers();
        }

        //[HttpPost("add")]
        //public async Task<IActionResult> Post([FromBody] UsersModel users)
        //{
        //    var createduser = await _userService.CreateUser(users);
        //    var routeValue = new { id = createduser.Id };
        //    return CreatedAtRoute(routeValue, createduser);
        //}

        [HttpPut("{id}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Put(int id, [FromBody] UsersModel users)
        {
            var updatedUser = await _userService.UpdateUser(id, users);
            return Ok(updatedUser);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "1")] // faqat Admin
        public async Task<IActionResult> Delete(int id)
        {
            await _userService.DeleteUser(id);


            // Barcha WebSocket clientlarga xabar yuborish
            await _webSocketService.BroadcastAsync($"Foydalanuvchi ID: {id} o‘chirildi.");
            return Ok("User deleted");
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetUserById(id);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

    }
}
