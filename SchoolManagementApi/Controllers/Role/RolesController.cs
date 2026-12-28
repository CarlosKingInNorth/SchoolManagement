using SchoolManagementLib;
using SchoolManagementLib.Role;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagement.API.Controllers.Role
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoles oImplement;
        public RolesController(IRoles oRolesInterface)
        {
            oImplement = oRolesInterface;
        }

        [HttpGet]
        public async Task<List<Roles>> GetAllRoles()
        {
            return await oImplement.GetAllRoles();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Roles item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}