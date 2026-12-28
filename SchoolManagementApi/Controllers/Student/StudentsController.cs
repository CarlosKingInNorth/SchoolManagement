using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Student;

namespace SchoolManagementApi.Controllers.Student
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudents oImplement;
        public StudentsController(IStudents oStudentsInterface)
        {
            oImplement = oStudentsInterface;
        }

        [HttpGet]
        public async Task<List<Students>> GetAllStudents()
        {
            return await oImplement.GetAllStudents();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Students item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
