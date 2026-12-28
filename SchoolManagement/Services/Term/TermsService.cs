using SchoolManagementLib;
using SchoolManagementLib.Term;
using System.Net.Http.Json;

namespace SchoolManagement.DataServices.Term
{
    public class TermsService : ITerms
    {
        private readonly HttpClient oHttpClient;
        public TermsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Terms>> GetAllTerms()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Terms>>("api/Terms");
                return result ?? new List<Terms>();
            }
            catch (HttpRequestException)
            {
                return new List<Terms>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Terms item)
        {
            var response = await oHttpClient.PostAsJsonAsync("api/Terms/", item);


            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"{(int)response.StatusCode} {response.StatusCode}: {errorBody}");
            }
            return await response.Content.ReadFromJsonAsync<Resultat>();
        }
    }
}