using SchoolManagementLib;
using SchoolManagementLib.Term;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagement.API.Controllers.Term
{
    [Route("api/[controller]")]
    [ApiController]
    public class TermsController : ControllerBase
    {
        private readonly ITerms oImplement;
        public TermsController(ITerms oTermsInterface)
        {
            oImplement = oTermsInterface;
        }

        [HttpGet]
        public async Task<List<Terms>> GetAllTerms()
        {
            return await oImplement.GetAllTerms();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Terms item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}