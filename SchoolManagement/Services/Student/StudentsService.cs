using SchoolManagementLib;
using SchoolManagementLib.Student;

namespace SchoolManagement.Services.Student
{
    public class StudentsService : IStudents
    {
        private readonly HttpClient oHttpClient;
        public StudentsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Students>> GetAllStudents()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Students>>("api/Students");
                return result ?? new List<Students>();
            }
            catch (HttpRequestException)
            {
                return new List<Students>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Students item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Students/", item);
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
