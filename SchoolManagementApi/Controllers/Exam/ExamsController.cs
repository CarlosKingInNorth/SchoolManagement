using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Exam;

namespace SchoolManagementApi.Controllers.Exam
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamsController : ControllerBase
    {
        private readonly IExams oImplement;
        public ExamsController(IExams oExamsInterface)
        {
            oImplement = oExamsInterface;
        }

        [HttpGet]
        public async Task<List<Exams>> GetAllExams()
        {
            return await oImplement.GetAllExams();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Exams item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
