using SchoolManagementLib;
using SchoolManagementLib.StudentInvoice;

namespace SchoolManagement.Services.StudentInvoice
{
    public class StudentInvoicesService : IStudentInvoices
    {
        private readonly HttpClient oHttpClient;
        public StudentInvoicesService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<StudentInvoices>> GetAllStudentInvoices()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<StudentInvoices>>("api/StudentInvoices");
                return result ?? new List<StudentInvoices>();
            }
            catch (HttpRequestException)
            {
                return new List<StudentInvoices>();
            }
        }

        public async Task<Resultat> GetUpdateResult(StudentInvoices item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/StudentInvoices/", item);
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
