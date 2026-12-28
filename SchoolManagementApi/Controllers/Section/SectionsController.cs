using SchoolManagementLib;
using SchoolManagementLib.Section;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagement.API.Controllers.Section
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionsController : ControllerBase
    {
        private readonly ISections oImplement;
        public SectionsController(ISections oSectionsInterface)
        {
            oImplement = oSectionsInterface;
        }

        [HttpGet]
        public async Task<List<Sections>> GetAllSections()
        {
            return await oImplement.GetAllSections();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Sections item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}