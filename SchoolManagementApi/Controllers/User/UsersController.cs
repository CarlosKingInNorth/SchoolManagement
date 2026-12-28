using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.User;

namespace SchoolManagementApi.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsers oImplement;
        public UsersController(IUsers oUsersInterface)
        {
            oImplement = oUsersInterface;
        }

        [HttpGet]
        public async Task<List<Users>> GetAllUsers()
        {
            return await oImplement.GetAllUsers();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Users item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
