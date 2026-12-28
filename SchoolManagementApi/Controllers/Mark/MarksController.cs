using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Mark;

namespace SchoolManagementApi.Controllers.Mark
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarksController : ControllerBase
    {
        private readonly IMarks oImplement;
        public MarksController(IMarks oMarksInterface)
        {
            oImplement = oMarksInterface;
        }

        [HttpGet]
        public async Task<List<Marks>> GetMarks(
            [FromQuery] int? assessmentId, [FromQuery] int? studentId, [FromQuery] int? examId)
        {
            return await oImplement.GetMarks(assessmentId, studentId, examId);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Marks item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
