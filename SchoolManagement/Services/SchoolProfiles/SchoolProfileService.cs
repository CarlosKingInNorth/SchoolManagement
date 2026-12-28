using SchoolManagementLib;
using SchoolManagementLib.SchoolProfiles;

namespace SchoolManagement.Services.SchoolProfiles
{
    public class SchoolProfileService : ISchoolProfile
    {
        private readonly HttpClient ohttpClient;
        public SchoolProfileService(HttpClient httpClient) => ohttpClient = httpClient;

        public async Task<SchoolProfile> GetProfile()
        {
            try
            {
                return await ohttpClient.GetFromJsonAsync<SchoolProfile>("api/SchoolProfile");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine("HTTP ERROR: " + ex.Message);
                return null;
            }
        }

        public async Task<Resultat> GetUpdateResult(SchoolProfile item)
        {
            var response = await ohttpClient.PostAsJsonAsync("api/SchoolProfile/", item);


            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"{(int)response.StatusCode} {response.StatusCode}: {errorBody}");
            }
            return await response.Content.ReadFromJsonAsync<Resultat>();
            //? await response.Content.ReadFromJsonAsync<Resultat>()
            //: new Resultat { Result = "Request failed" };
        }
    }
}