using SchoolManagementLib;
using SchoolManagementLib.Guardian;

namespace SchoolManagement.Services.Guardian
{
    public class StudentGuardiansService : IStudentGuardians
    {
        private readonly HttpClient oHttpClient;
        public StudentGuardiansService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<StudentGuardians>> GetStudentGuardians(int studentId)
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<StudentGuardians>>($"api/StudentGuardians/{studentId}");
                return result ?? new List<StudentGuardians>();
            }
            catch (HttpRequestException)
            {
                return new List<StudentGuardians>();
            }
        }

        public async Task<Resultat> GetUpdateResult(StudentGuardians item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/StudentGuardians/", item);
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
