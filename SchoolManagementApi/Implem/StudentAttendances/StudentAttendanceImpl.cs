using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.StudentAttendances;
using System.Data;

namespace SchoolManagementApi.Implem.StudentAttendances
{
    public class StudentAttendanceImpl : IStudentAttendance
    {
        private readonly string connectionString;
        public StudentAttendanceImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<StudentAttendance>> GetStudentAttendance(
            int? classId = null, int? sectionId = null, int? studentId = null,
            DateTime? attendanceDate = null, DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var itemList = new List<StudentAttendance>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ClassId", classId);
                oParameters.Add("@SectionId", sectionId);
                oParameters.Add("@StudentId", studentId);
                oParameters.Add("@AttendanceDate", attendanceDate);
                oParameters.Add("@DateFrom", dateFrom);
                oParameters.Add("@DateTo", dateTo);

                var vList = await oCon.QueryAsync<StudentAttendance>(
                    "Ps_GetStudentAttendance", oParameters, commandType: CommandType.StoredProcedure);
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(StudentAttendance item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@StudentId", item.StudentId);
                oParameters.Add("@ClassId", item.ClassId);
                oParameters.Add("@SectionId", item.SectionId);
                oParameters.Add("@AttendanceDate", item.AttendanceDate);
                oParameters.Add("@Status", item.Status);
                oParameters.Add("@RecordedByStaffId", item.RecordedByStaffId);
                oParameters.Add("@Remarks", item.Remarks);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_StudentAttendance", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
