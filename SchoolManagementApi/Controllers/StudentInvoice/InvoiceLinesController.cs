using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.StudentInvoice;

namespace SchoolManagementApi.Controllers.StudentInvoice
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceLinesController : ControllerBase
    {
        private readonly IInvoiceLines oImplement;
        public InvoiceLinesController(IInvoiceLines oInvoiceLinesInterface)
        {
            oImplement = oInvoiceLinesInterface;
        }

        [HttpGet("{invoiceId}")]
        public async Task<List<InvoiceLines>> GetInvoiceLines(int invoiceId)
        {
            return await oImplement.GetInvoiceLines(invoiceId);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] InvoiceLines item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
