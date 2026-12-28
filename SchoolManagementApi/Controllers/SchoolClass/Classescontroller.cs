using SchoolManagementLib;
using SchoolManagementLib.SchoolClass;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagement.API.Controllers.SchoolClass
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassesController : ControllerBase
    {
        private readonly IClasses oImplement;
        public ClassesController(IClasses oClassesInterface)
        {
            oImplement = oClassesInterface;
        }

        [HttpGet]
        public async Task<List<Classes>> GetAllClasses()
        {
            return await oImplement.GetAllClasses();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Classes item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}