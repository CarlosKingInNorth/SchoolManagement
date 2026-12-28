using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementLib.Announcement;

namespace SchoolManagementApi.Controllers.Announcement
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnnouncementsController : ControllerBase
    {
        private readonly IAnnouncements oImplement;
        public AnnouncementsController(IAnnouncements oAnnouncementsInterface)
        {
            oImplement = oAnnouncementsInterface;
        }

        [HttpGet]
        public async Task<List<Announcements>> GetAllAnnouncements()
        {
            return await oImplement.GetAllAnnouncements();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Announcements item)
        {
            if (!ModelState.IsValid) return BadRequest(new { message = "Invalid data" });
            var res = await oImplement.GetUpdateResult(item);
            return Ok(res);
        }
    }
}
