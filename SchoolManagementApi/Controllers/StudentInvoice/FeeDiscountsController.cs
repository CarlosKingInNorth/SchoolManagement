using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.StudentInvoice;

namespace SchoolManagementApi.Controllers.StudentInvoice
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeDiscountsController : ControllerBase
    {
        private readonly IFeeDiscounts oImplement;
        public FeeDiscountsController(IFeeDiscounts oFeeDiscountsInterface)
        {
            oImplement = oFeeDiscountsInterface;
        }

        [HttpGet("{invoiceId}")]
        public async Task<List<FeeDiscounts>> GetFeeDiscounts(int invoiceId)
        {
            return await oImplement.GetFeeDiscounts(invoiceId);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] FeeDiscounts item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
