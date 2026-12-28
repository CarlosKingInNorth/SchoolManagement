using SchoolManagementLib;
using SchoolManagementLib.Role;
using System.Net.Http.Json;

namespace SchoolManagement.DataServices.Role
{
    public class RolesService : IRoles
    {
        private readonly HttpClient oHttpClient;
        public RolesService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<Roles>> GetAllRoles()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<Roles>>("api/Roles");
                return result ?? new List<Roles>();
            }
            catch (HttpRequestException)
            {
                return new List<Roles>();
            }
        }

        public async Task<Resultat> GetUpdateResult(Roles item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/Roles/", item);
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