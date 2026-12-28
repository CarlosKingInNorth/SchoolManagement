using SchoolManagementLib;
using SchoolManagementLib.SchoolClass;
using System.Net.Http.Json;

namespace SchoolManagement.DataServices.SchoolClass
{
    public class ClassesService : IClasses
    {
        private readonly HttpClient oHttpClient;
        public ClassesService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Classes>> GetAllClasses()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Classes>>("api/Classes");
                return result ?? new List<Classes>();
            }
            catch (HttpRequestException)
            {
                return new List<Classes>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Classes item)
        {
            var response = await oHttpClient.PostAsJsonAsync("api/Classes/", item);


            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"{(int)response.StatusCode} {response.StatusCode}: {errorBody}");
            }
            return await response.Content.ReadFromJsonAsync<Resultat>();
        }
    }
}