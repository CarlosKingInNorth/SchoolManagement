using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.SchoolProfiles;
using System.Data;

namespace SchoolManagementApi.Implem.SchoolProfiles
{
    public class SchoolProfileImpl : ISchoolProfile
    {
        private readonly string connectionString;
        public SchoolProfileImpl(IConfiguration configuratrion)
        {
            connectionString = configuratrion.GetConnectionString("ApiConnection")!;
        }

        Resultat oResultat = new Resultat();

        public async Task<SchoolProfile> GetProfile()
        {
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var result = await oCon.QueryFirstOrDefaultAsync<SchoolProfile>(
                    "Ps_GetSchoolProfile", commandType: CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<Resultat> GetUpdateResult(SchoolProfile item)
        {
            oResultat = new Resultat();
            try
            {
                using (IDbConnection oCon = new SqlConnection(connectionString))
                {
                    if (oCon.State == ConnectionState.Closed) oCon.Open();
                    var oRecord = await oCon.QueryAsync<Resultat>("Ps_SchoolProfile", RenseignerPrmUpdate(item), commandType: CommandType.StoredProcedure);
                    oResultat = oRecord.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                oResultat.Result = ex.Message;
            }
            return oResultat;
        }

        private DynamicParameters RenseignerPrmUpdate(SchoolProfile item)
        {
            var p = new DynamicParameters();
            p.Add("@ID", item.ID);
            p.Add("@SchoolName", item.SchoolName);
            p.Add("@Address", item.Address);
            p.Add("@Phone", item.Phone);
            p.Add("@Email", item.Email);
            p.Add("@LogoUrl", item.LogoUrl);
            p.Add("@TpMaj", item.TpMaj);
            return p;
        }
    }
}