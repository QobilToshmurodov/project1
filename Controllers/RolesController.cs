using Microsoft.AspNetCore.Mvc;
using Project1.Models;
using Project1.Services;
using Project1.Servises;

namespace Project1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : Controller
    {
        private readonly RoleService _roleService;

        public RolesController(RoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet("all")]
        public async Task<IEnumerable<RolesModel>> GetAllRole()
        {
            return await _roleService.GetAllRoles();
        }

        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] RolesModel role)
        {
            var createdroles= await _roleService.CreateRole(role);
            var routeValue= new {id=createdroles.Id};
            return CreatedAtRoute(routeValue, createdroles);
        }
        [HttpPut]
        public async Task<IActionResult> Put(int id, [FromBody] RolesModel role)
        {
            var updatedrole = await _roleService.UpdateRoles(id, role);
            return Ok(updatedrole);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            await _roleService.DeleteRole(id);
            return Ok("Role deleted");
        }
        [HttpGet]
        public async Task<IActionResult> GetRoleById(int id)
        {
            var role=await _roleService.GetRoleById(id);
            if(role == null)
                return NotFound("Role not faund");
            return Ok(role);
        }


    }
}
