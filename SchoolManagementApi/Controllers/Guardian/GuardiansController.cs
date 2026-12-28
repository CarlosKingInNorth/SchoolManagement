using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Guardian;

namespace SchoolManagementApi.Controllers.Guardian
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuardiansController : ControllerBase
    {
        private readonly IGuardians oImplement;
        public GuardiansController(IGuardians oGuardiansInterface)
        {
            oImplement = oGuardiansInterface;
        }

        [HttpGet]
        public async Task<List<Guardians>> GetAllGuardians()
        {
            return await oImplement.GetAllGuardians();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Guardians item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
