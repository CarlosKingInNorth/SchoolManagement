using SchoolManagementLib;
using SchoolManagementLib.StudentInvoice;

namespace SchoolManagement.Services.StudentInvoice
{
    public class FeeDiscountsService : IFeeDiscounts
    {
        private readonly HttpClient oHttpClient;
        public FeeDiscountsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<FeeDiscounts>> GetFeeDiscounts(int invoiceId)
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<FeeDiscounts>>($"api/FeeDiscounts/{invoiceId}");
                return result ?? new List<FeeDiscounts>();
            }
            catch (HttpRequestException)
            {
                return new List<FeeDiscounts>();
            }
        }

        public async Task<Resultat> GetUpdateResult(FeeDiscounts item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/FeeDiscounts/", item);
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
