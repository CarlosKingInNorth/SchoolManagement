using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.Staffs;
using System.Data;

namespace SchoolManagementApi.Implem.Staffs
{
    public class StaffImpl : IStaff
    {
        private readonly string connectionString;
        public StaffImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Staff>> GetAllStaff()
        {
            var itemList = new List<Staff>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<Staff>("SELECT * FROM Staff ORDER BY LastName, FirstName");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Staff item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@FirstName", item.FirstName);
                oParameters.Add("@LastName", item.LastName);
                oParameters.Add("@Phone", item.Phone);
                oParameters.Add("@Email", item.Email);
                oParameters.Add("@RoleId", item.RoleId);
                oParameters.Add("@HireDate", item.HireDate);
                oParameters.Add("@IsActive", item.IsActive);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Staff", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
