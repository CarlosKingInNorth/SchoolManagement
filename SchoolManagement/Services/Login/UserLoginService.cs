using SchoolManagementLib.Login;

namespace SchoolManagement.Services.Login
{
    public class UserLoginService : IUserLogin
    {
        private readonly HttpClient oHttpClient;

        public UserLoginService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<UserLoginData> GetAuthentication(UserLoginParam oUserLoginParam)
        {
            UserLoginData oResult = new UserLoginData();

            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/UserLogin/", oUserLoginParam);

                if (response.IsSuccessStatusCode)
                {
                    oResult = await response.Content.ReadFromJsonAsync<UserLoginData>();
                }
                else
                {
                    oResult.Response = "A connection error occurred";
                }
            }
            catch (Exception ex)
            {
                oResult.Response = ex.Message;
            }

            return oResult;
        }
    }
}