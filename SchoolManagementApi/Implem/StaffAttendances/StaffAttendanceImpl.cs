using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.StaffAttendances;
using System.Data;

namespace SchoolManagementApi.Implem.StaffAttendances
{
    public class StaffAttendanceImpl : IStaffAttendance
    {
        private readonly string connectionString;
        public StaffAttendanceImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<StaffAttendance>> GetStaffAttendance(
    int? staffId = null, DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var itemList = new List<StaffAttendance>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@StaffId", staffId);
                oParameters.Add("@DateFrom", dateFrom);
                oParameters.Add("@DateTo", dateTo);

                var vList = await oCon.QueryAsync(
                    "Ps_GetStaffAttendance", oParameters, commandType: CommandType.StoredProcedure);

                foreach (var row in vList)
                {
                    var dict = (IDictionary<string, object>)row;

                    itemList.Add(new StaffAttendance
                    {
                        ID = row.ID,
                        StaffId = row.StaffId,
                        AttendanceDate = row.AttendanceDate,
                        Status = row.Status,
                        CheckInTime = dict["CheckInTime"] is TimeSpan tsIn ? TimeOnly.FromTimeSpan(tsIn) : (TimeOnly?)null,
                        CheckOutTime = dict["CheckOutTime"] is TimeSpan tsOut ? TimeOnly.FromTimeSpan(tsOut) : (TimeOnly?)null,
                        Remarks = row.Remarks,
                        StaffName = row.StaffName,
                        RoleName = row.RoleName
                    });
                }
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(StaffAttendance item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@StaffId", item.StaffId);
                oParameters.Add("@AttendanceDate", item.AttendanceDate);
                oParameters.Add("@Status", item.Status);
                 oParameters.Add("@CheckInTime", item.CheckInTime?.ToTimeSpan(), DbType.Time);
        oParameters.Add("@CheckOutTime", item.CheckOutTime?.ToTimeSpan(), DbType.Time);
                oParameters.Add("@Remarks", item.Remarks);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_StaffAttendance", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
