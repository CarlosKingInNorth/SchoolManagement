using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.StudentInvoice;

namespace SchoolManagementApi.Controllers.StudentInvoice
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentInvoicesController : ControllerBase
    {
        private readonly IStudentInvoices oImplement;
        public StudentInvoicesController(IStudentInvoices oStudentInvoicesInterface)
        {
            oImplement = oStudentInvoicesInterface;
        }

        [HttpGet]
        public async Task<List<StudentInvoices>> GetAllStudentInvoices()
        {
            return await oImplement.GetAllStudentInvoices();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] StudentInvoices item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
