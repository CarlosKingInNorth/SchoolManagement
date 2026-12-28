using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.StaffAttendances;

namespace SchoolManagementApi.Controllers.StaffAttendances
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffAttendanceController : ControllerBase
    {
        private readonly IStaffAttendance oImplement;
        public StaffAttendanceController(IStaffAttendance oStaffAttendanceInterface)
        {
            oImplement = oStaffAttendanceInterface;
        }

        [HttpGet]
        public async Task<List<StaffAttendance>> GetStaffAttendance(
            [FromQuery] int? staffId, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo)
        {
            return await oImplement.GetStaffAttendance(staffId, dateFrom, dateTo);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] StaffAttendance item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
