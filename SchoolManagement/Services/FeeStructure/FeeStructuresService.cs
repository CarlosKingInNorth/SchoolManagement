using SchoolManagementLib;
using SchoolManagementLib.FeeStructure;

namespace SchoolManagement.Services.FeeStructure
{
    public class FeeStructuresService : IFeeStructures
    {
        private readonly HttpClient oHttpClient;
        public FeeStructuresService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<FeeStructures>> GetAllFeeStructures()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<FeeStructures>>("api/FeeStructures");
                return result ?? new List<FeeStructures>();
            }
            catch (HttpRequestException)
            {
                return new List<FeeStructures>();
            }
        }

        public async Task<Resultat> GetUpdateResult(FeeStructures item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/FeeStructures/", item);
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
