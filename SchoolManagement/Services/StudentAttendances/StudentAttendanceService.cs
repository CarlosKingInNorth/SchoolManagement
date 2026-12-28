using SchoolManagementLib;
using SchoolManagementLib.StudentAttendances;

namespace SchoolManagement.Services.StudentAttendances
{
    public class StudentAttendanceService : IStudentAttendance
    {
        private readonly HttpClient oHttpClient;
        public StudentAttendanceService(HttpClient httpClient)
        {
            oHttpClient = httpClient;
        }

        public async Task<List<StudentAttendance>> GetStudentAttendance(
            int? classId = null, int? sectionId = null, int? studentId = null,
            DateTime? attendanceDate = null, DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            try
            {
                var query = new List<string>();
                if (classId.HasValue) query.Add($"classId={classId}");
                if (sectionId.HasValue) query.Add($"sectionId={sectionId}");
                if (studentId.HasValue) query.Add($"studentId={studentId}");
                if (attendanceDate.HasValue) query.Add($"attendanceDate={attendanceDate:yyyy-MM-dd}");
                if (dateFrom.HasValue) query.Add($"dateFrom={dateFrom:yyyy-MM-dd}");
                if (dateTo.HasValue) query.Add($"dateTo={dateTo:yyyy-MM-dd}");

                var url = "api/StudentAttendance" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
                var result = await oHttpClient.GetFromJsonAsync<List<StudentAttendance>>(url);
                return result ?? new List<StudentAttendance>();
            }
            catch (HttpRequestException)
            {
                return new List<StudentAttendance>();
            }
        }

        public async Task<Resultat> GetUpdateResult(StudentAttendance item)
        {
            var oResult = new Resultat();
            try
            {
                var response = await oHttpClient.PostAsJsonAsync("api/StudentAttendance/", item);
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
