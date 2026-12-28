using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.User;
using System.Data;

namespace SchoolManagementApi.Implem.User
{
    public class UsersImpl : IUsers
    {
        private readonly string connectionString;
        public UsersImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Users>> GetAllUsers()
        {
            var itemList = new List<Users>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                // Never select PasswordHash out to the client list view — it isn't
                // needed there and there's no reason to ship hashes over the wire
                // more than once (the create/edit round trip already needs it).
                var vList = await oCon.QueryAsync<Users>(
                    "SELECT ID, Username, StaffId, RoleId, IsActive, CreatedAt FROM Users ORDER BY Username");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Users item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@Username", item.Username);
                oParameters.Add("@PasswordHash", item.PasswordHash);
                oParameters.Add("@StaffId", item.StaffId);
                oParameters.Add("@RoleId", item.RoleId);
                oParameters.Add("@IsActive", item.IsActive);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Users", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
