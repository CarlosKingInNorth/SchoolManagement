using SchoolManagementLib;
using SchoolManagementLib.AcademicYear;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagement.API.Controllers.AcademicYear
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcademicYearsController : ControllerBase
    {
        private readonly IAcademicYears oImplement;
        public AcademicYearsController(IAcademicYears oAcademicYearsInterface)
        {
            oImplement = oAcademicYearsInterface;
        }

        [HttpGet]
        public async Task<List<AcademicYears>> GetAllAcademicYears()
        {
            return await oImplement.GetAllAcademicYears();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AcademicYears item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}