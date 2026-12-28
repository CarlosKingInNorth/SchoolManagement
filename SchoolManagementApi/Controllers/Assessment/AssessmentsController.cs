using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Assessment;

namespace SchoolManagementApi.Controllers.Assessment
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssessmentsController : ControllerBase
    {
        private readonly IAssessments oImplement;
        public AssessmentsController(IAssessments oAssessmentsInterface)
        {
            oImplement = oAssessmentsInterface;
        }

        [HttpGet]
        public async Task<List<Assessments>> GetAllAssessments()
        {
            return await oImplement.GetAllAssessments();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Assessments item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
