using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.Timetables;
using System.Data;

namespace SchoolManagementApi.Implem.Timetables
{
    public class TimetableImpl : ITimetable
    {
        private readonly string connectionString;
        public TimetableImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Timetable>> GetAllTimetable()
        {
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync("SELECT * FROM Timetable ORDER BY DayOfWeek, StartTime");
                return DapperExtensions.MapRows<Timetable>(vList);
            }
        }

        public async Task<Resultat> GetUpdateResult(Timetable item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@ClassId", item.ClassId);
                oParameters.Add("@SectionId", item.SectionId);
                oParameters.Add("@SubjectId", item.SubjectId);
                oParameters.Add("@StaffId", item.StaffId);
                oParameters.Add("@RoomId", item.RoomId);
                oParameters.Add("@TermId", item.TermId);
                oParameters.Add("@DayOfWeek", item.DayOfWeek);
                oParameters.Add("@StartTime", item.StartTime?.ToTimeSpan(), DbType.Time);
                oParameters.Add("@EndTime", item.EndTime?.ToTimeSpan(), DbType.Time);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Timetable", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
