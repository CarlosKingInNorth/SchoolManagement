using SchoolManagementLib;
using SchoolManagementLib.Timetables;

namespace SchoolManagement.Services.Timetables
{
    public class TimetableService : ITimetable
    {
        private readonly HttpClient oHttpClient;
        public TimetableService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Timetable>> GetAllTimetable()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Timetable>>("api/Timetable");
                return result ?? new List<Timetable>();
            }
            catch (HttpRequestException)
            {
                return new List<Timetable>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Timetable item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Timetable/", item);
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
