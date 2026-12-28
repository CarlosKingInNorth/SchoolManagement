using SchoolManagementLib;
using SchoolManagementLib.User;

namespace SchoolManagement.Services.User
{
    public class UsersService : IUsers
    {
        private readonly HttpClient oHttpClient;
        public UsersService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Users>> GetAllUsers()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Users>>("api/Users");
                return result ?? new List<Users>();
            }
            catch (HttpRequestException)
            {
                return new List<Users>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Users item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Users/", item);
                if (response.IsSuccessStatusCode)
                    oResult = await response.Content.ReadFromJsonAsync<Resultat>();
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    oResult.Result = !string.IsNullOrEmpty(errorContent)
                        ? errorContent
                        : $"Error {(int)response.StatusCode}: {response.ReasonPhrase}";
                }
            }
            catch (Exception ex)
            {
                oResult.Result = ex.Message;
            }
            return oResult;
        }
    }
}
