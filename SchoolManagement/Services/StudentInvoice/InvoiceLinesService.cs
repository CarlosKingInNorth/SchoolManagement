using SchoolManagementLib;
using SchoolManagementLib.StudentInvoice;

namespace SchoolManagement.Services.StudentInvoice
{
    public class InvoiceLinesService : IInvoiceLines
    {
        private readonly HttpClient oHttpClient;
        public InvoiceLinesService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<InvoiceLines>> GetInvoiceLines(int invoiceId)
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<InvoiceLines>>($"api/InvoiceLines/{invoiceId}");
                return result ?? new List<InvoiceLines>();
            }
            catch (HttpRequestException)
            {
                return new List<InvoiceLines>();
            }
        }

        public async Task<Resultat> GetUpdateResult(InvoiceLines item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/InvoiceLines/", item);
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
