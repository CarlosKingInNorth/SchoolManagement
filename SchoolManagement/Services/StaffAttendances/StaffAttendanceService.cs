using SchoolManagementLib;
using SchoolManagementLib.StaffAttendances;

namespace SchoolManagement.Services.StaffAttendances
{
    public class StaffAttendanceService : IStaffAttendance
    {
        private readonly HttpClient oHttpClient;
        public StaffAttendanceService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<StaffAttendance>> GetStaffAttendance(
            int? staffId = null, DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            try
            {
                var query = new List<string>();
                if (staffId.HasValue) query.Add($"staffId={staffId}");
                if (dateFrom.HasValue) query.Add($"dateFrom={dateFrom:yyyy-MM-dd}");
                if (dateTo.HasValue) query.Add($"dateTo={dateTo:yyyy-MM-dd}");

                var url = "api/StaffAttendance" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
                var result = await oHttpClient.GetFromJsonAsync<List<StaffAttendance>>(url);
                return result ?? new List<StaffAttendance>();
            }
            catch (HttpRequestException)
            {
                return new List<StaffAttendance>();
            }
        }

        public async Task<Resultat> GetUpdateResult(StaffAttendance item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/StaffAttendance/", item);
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
