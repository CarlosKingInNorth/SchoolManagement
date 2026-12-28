using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.Guardian;
using System.Data;

namespace SchoolManagementApi.Implem.Guardian
{
    public class GuardiansImpl : IGuardians
    {
        private readonly string connectionString;
        public GuardiansImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Guardians>> GetAllGuardians()
        {
            var itemList = new List<Guardians>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<Guardians>("SELECT * FROM Guardians ORDER BY LastName, FirstName");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Guardians item)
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
                oParameters.Add("@Address", item.Address);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Guardians", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
