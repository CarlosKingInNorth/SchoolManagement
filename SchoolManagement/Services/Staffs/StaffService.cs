using SchoolManagementLib;
using SchoolManagementLib.Staffs;

namespace SchoolManagement.Services.Staffs
{
    public class StaffService : IStaff
    {
        private readonly HttpClient oHttpClient;
        public StaffService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Staff>> GetAllStaff()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Staff>>("api/Staff");
                return result ?? new List<Staff>();
            }
            catch (HttpRequestException)
            {
                return new List<Staff>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Staff item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Staff/", item);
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
