using SchoolManagementLib;
using SchoolManagementLib.Section;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SchoolManagement.API.DataIntImplem.Section
{
    public class SectionsImpl : ISections
    {
        private readonly string connectionString;
        public SectionsImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Sections>> GetAllSections()
        {
            var itemList = new List<Sections>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<Sections>("SELECT * FROM Sections ORDER BY SectionName");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Sections item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@ClassId", item.ClassId);
                oParameters.Add("@SectionName", item.SectionName);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Sections", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}