using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.FeeStructure;

namespace SchoolManagementApi.Controllers.FeeStructure
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeStructuresController : ControllerBase
    {
        private readonly IFeeStructures oImplement;
        public FeeStructuresController(IFeeStructures oFeeStructuresInterface)
        {
            oImplement = oFeeStructuresInterface;
        }

        [HttpGet]
        public async Task<List<FeeStructures>> GetAllFeeStructures()
        {
            return await oImplement.GetAllFeeStructures();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] FeeStructures item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
