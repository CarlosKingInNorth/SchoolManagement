using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Guardian;

namespace SchoolManagementApi.Controllers.Guardian
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentGuardiansController : ControllerBase
    {
        private readonly IStudentGuardians oImplement;
        public StudentGuardiansController(IStudentGuardians oStudentGuardiansInterface)
        {
            oImplement = oStudentGuardiansInterface;
        }

        [HttpGet("{studentId}")]
        public async Task<List<StudentGuardians>> GetStudentGuardians(int studentId)
        {
            return await oImplement.GetStudentGuardians(studentId);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] StudentGuardians item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
