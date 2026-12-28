using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.SchoolProfiles;

namespace SchoolManagementApi.Controllers.SchoolProfiles
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolProfileController : ControllerBase
    {
        private readonly ISchoolProfile oImplement;
        public SchoolProfileController(ISchoolProfile oInterface)
        {
            this.oImplement = oInterface;
        }

        [HttpGet]
        public async Task<SchoolProfile> GetProfile() => await oImplement.GetProfile();

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SchoolProfile item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}