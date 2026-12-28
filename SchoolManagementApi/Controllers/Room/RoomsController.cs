using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Room;

namespace SchoolManagementApi.Controllers.Room
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly IRooms oImplement;
        public RoomsController(IRooms oRoomsInterface)
        {
            oImplement = oRoomsInterface;
        }

        [HttpGet]
        public async Task<List<Rooms>> GetAllRooms()
        {
            return await oImplement.GetAllRooms();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Rooms item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
