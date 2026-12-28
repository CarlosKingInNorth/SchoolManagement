using SchoolManagementLib;
using SchoolManagementLib.Subject;

namespace SchoolManagement.Services.Subject
{
    public class SubjectsService : ISubjects
    {
        private readonly HttpClient oHttpClient;
        public SubjectsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Subjects>> GetAllSubjects()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Subjects>>("api/Subjects");
                return result ?? new List<Subjects>();
            }
            catch (HttpRequestException)
            {
                return new List<Subjects>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Subjects item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Subjects/", item);
                if (response.IsSuccessStatusCode)
                    oResult = await response.Content.ReadFromJsonAsync<Resultat>();
                else
                    oResult.Result = "A connection error occurred";
            }
            catch (Exception ex)
            {
                oResult.Result = ex.Message;
            }
            return oResult;
        }
    }
}
