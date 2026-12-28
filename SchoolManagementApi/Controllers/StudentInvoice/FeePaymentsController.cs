using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.StudentInvoice;

namespace SchoolManagementApi.Controllers.StudentInvoice
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeePaymentsController : ControllerBase
    {
        private readonly IFeePayments oImplement;
        public FeePaymentsController(IFeePayments oFeePaymentsInterface)
        {
            oImplement = oFeePaymentsInterface;
        }

        [HttpGet]
        public async Task<List<FeePayments>> GetAllFeePayments()
        {
            return await oImplement.GetAllFeePayments();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] FeePayments item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
