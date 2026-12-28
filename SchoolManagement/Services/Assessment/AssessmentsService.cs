using SchoolManagementLib;
using SchoolManagementLib.Assessment;

namespace SchoolManagement.Services.Assessment
{
    public class AssessmentsService : IAssessments
    {
        private readonly HttpClient oHttpClient;
        public AssessmentsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Assessments>> GetAllAssessments()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Assessments>>("api/Assessments");
                return result ?? new List<Assessments>();
            }
            catch (HttpRequestException)
            {
                return new List<Assessments>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Assessments item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Assessments/", item);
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
