using SchoolManagementLib;
using SchoolManagementLib.Exam;

namespace SchoolManagement.Services.Exam
{
    public class ExamsService : IExams
    {
        private readonly HttpClient oHttpClient;
        public ExamsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Exams>> GetAllExams()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Exams>>("api/Exams");
                return result ?? new List<Exams>();
            }
            catch (HttpRequestException)
            {
                return new List<Exams>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Exams item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Exams/", item);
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
