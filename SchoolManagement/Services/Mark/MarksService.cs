using SchoolManagementLib;
using SchoolManagementLib.Mark;

namespace SchoolManagement.Services.Mark
{
    public class MarksService : IMarks
    {
        private readonly HttpClient oHttpClient;
        public MarksService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Marks>> GetMarks(int? assessmentId = null, int? studentId = null, int? examId = null)
        {
            try
            {
                var query = new List<string>();
                if (assessmentId.HasValue) query.Add($"assessmentId={assessmentId}");
                if (studentId.HasValue) query.Add($"studentId={studentId}");
                if (examId.HasValue) query.Add($"examId={examId}");

                var url = "api/Marks" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
                var result = await oHttpClient.GetFromJsonAsync<List<Marks>>(url);
                return result ?? new List<Marks>();
            }
            catch (HttpRequestException)
            {
                return new List<Marks>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Marks item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Marks/", item);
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
