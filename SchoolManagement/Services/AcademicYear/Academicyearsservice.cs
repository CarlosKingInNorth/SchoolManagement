using SchoolManagementLib;
using SchoolManagementLib.AcademicYear;
using System.Net.Http.Json;

namespace SchoolManagement.DataServices.AcademicYear
{
    public class AcademicYearsService : IAcademicYears
    {
        private readonly HttpClient oHttpClient;
        public AcademicYearsService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<AcademicYears>> GetAllAcademicYears()
        {
            try
            {
                var result = await oHttpClient.GetFromJsonAsync<List<AcademicYears>>("api/AcademicYears");
                return result ?? new List<AcademicYears>();
            }
            catch (HttpRequestException)
            {
                return new List<AcademicYears>();
            }
        }

        public async Task<Resultat> GetUpdateResult(AcademicYears item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/AcademicYears/", item);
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