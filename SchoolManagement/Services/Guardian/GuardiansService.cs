using SchoolManagementLib;
using SchoolManagementLib.Guardian;

namespace SchoolManagement.Services.Guardian
{
    public class GuardiansService : IGuardians
    {
        private readonly HttpClient oHttpClient;
        public GuardiansService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Guardians>> GetAllGuardians()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Guardians>>("api/Guardians");
                return result ?? new List<Guardians>();
            }
            catch (HttpRequestException)
            {
                return new List<Guardians>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Guardians item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Guardians/", item);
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
