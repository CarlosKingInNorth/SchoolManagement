using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Staffs;

namespace SchoolManagementApi.Controllers.Staffs
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaff oImplement;
        public StaffController(IStaff oStaffInterface)
        {
            oImplement = oStaffInterface;
        }

        [HttpGet]
        public async Task<List<Staff>> GetAllStaff()
        {
            return await oImplement.GetAllStaff();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Staff item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
