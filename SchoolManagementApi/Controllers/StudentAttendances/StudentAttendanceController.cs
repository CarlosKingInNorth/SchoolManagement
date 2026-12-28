using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.StudentAttendances;

namespace SchoolManagementApi.Controllers.StudentAttendances
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAttendanceController : ControllerBase
    {
        private readonly IStudentAttendance oImplement;
        public StudentAttendanceController(IStudentAttendance oStudentAttendanceInterface)
        {
            oImplement = oStudentAttendanceInterface;
        }

        [HttpGet]
        public async Task<List<StudentAttendance>> GetStudentAttendance(
            [FromQuery] int? classId, [FromQuery] int? sectionId, [FromQuery] int? studentId,
            [FromQuery] DateTime? attendanceDate, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo)
        {
            return await oImplement.GetStudentAttendance(classId, sectionId, studentId, attendanceDate, dateFrom, dateTo);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] StudentAttendance item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
