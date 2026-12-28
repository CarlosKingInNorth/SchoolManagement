using SchoolManagementApi.Implem.Announcement;
using SchoolManagementLib;
using SchoolManagementLib.Announcement;

namespace SchoolManagement.Services.Announcement
{
    public class AnnouncementsService : IAnnouncements
    {
        private readonly HttpClient oHttpClient;
        public AnnouncementsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Announcements>> GetAllAnnouncements()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Announcements>>("api/Announcements");
                return result ?? new List<Announcements>();
            }
            catch (HttpRequestException)
            {
                return new List<Announcements>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Announcements item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Announcements/", item);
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
