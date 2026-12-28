using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Subject;

namespace SchoolManagementApi.Controllers.Subject
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjects oImplement;
        public SubjectsController(ISubjects oSubjectsInterface)
        {
            oImplement = oSubjectsInterface;
        }

        [HttpGet]
        public async Task<List<Subjects>> GetAllSubjects()
        {
            return await oImplement.GetAllSubjects();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Subjects item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
