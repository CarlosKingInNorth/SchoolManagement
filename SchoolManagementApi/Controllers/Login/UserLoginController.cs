using SchoolManagementLib.Login;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagementApi.Controllers.Login
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserLoginController : ControllerBase
    {
        private readonly IUserLogin oUserLogin;

        public UserLoginController(IUserLogin userLogin)
        {
            oUserLogin = userLogin;
        }

        [HttpPost]
        public async Task<UserLoginData> GetAuthentication([FromBody] UserLoginParam oUserLoginParam)
        {
            return await oUserLogin.GetAuthentication(oUserLoginParam);
        }
    }
}
