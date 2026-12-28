using SchoolManagementLib;
using SchoolManagementLib.StudentInvoice;

namespace SchoolManagement.Services.StudentInvoice
{
    public class FeePaymentsService : IFeePayments
    {
        private readonly HttpClient oHttpClient;
        public FeePaymentsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<FeePayments>> GetAllFeePayments()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<FeePayments>>("api/FeePayments");
                return result ?? new List<FeePayments>();
            }
            catch (HttpRequestException)
            {
                return new List<FeePayments>();
            }
        }

        public async Task<Resultat> GetUpdateResult(FeePayments item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/FeePayments/", item);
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
