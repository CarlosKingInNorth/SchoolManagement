using Dapper;
using SchoolManagementLib.Login;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SchoolManagementApi.Implem.Login
{
    public class UserLoginImpl : IUserLogin
    {
        private readonly string connectionString;
        public UserLoginImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<UserLoginData> GetAuthentication(UserLoginParam oUserLoginParam)
        {
            UserLoginData oResult = new UserLoginData();

            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@UserName", oUserLoginParam.UserName);
                oParameters.Add("@PassWord", oUserLoginParam.PassWord);

                var vRecord = await oCon.QueryAsync<UserLoginData>("Ps_Login", oParameters, commandType: CommandType.StoredProcedure);

                if (vRecord != null && vRecord.Count() > 0)
                {
                    oResult = vRecord.FirstOrDefault();
                }
                else
                {
                    oResult.Response = "No response from server";
                }
            }

            return oResult;
        }
    }
}
