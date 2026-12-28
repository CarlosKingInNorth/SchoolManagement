using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Timetables;

namespace SchoolManagementApi.Controllers.Timetables
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimetableController : ControllerBase
    {
        private readonly ITimetable oImplement;
        public TimetableController(ITimetable oTimetableInterface)
        {
            oImplement = oTimetableInterface;
        }

        [HttpGet]
        public async Task<List<Timetable>> GetAllTimetable()
        {
            return await oImplement.GetAllTimetable();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Timetable item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
