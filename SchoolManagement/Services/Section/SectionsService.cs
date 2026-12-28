using SchoolManagementLib;
using SchoolManagementLib.Section;
using System.Net.Http.Json;

namespace SchoolManagement.DataServices.Section
{
    public class SectionsService : ISections
    {
        private readonly HttpClient oHttpClient;
        public SectionsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Sections>> GetAllSections()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Sections>>("api/Sections");
                return result ?? new List<Sections>();
            }
            catch (HttpRequestException)
            {
                return new List<Sections>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Sections item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Sections/", item);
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