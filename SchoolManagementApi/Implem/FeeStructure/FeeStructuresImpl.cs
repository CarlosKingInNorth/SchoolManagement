using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.FeeStructure;
using System.Data;

namespace SchoolManagementApi.Implem.FeeStructure
{
    public class FeeStructuresImpl : IFeeStructures
    {
        private readonly string connectionString;
        public FeeStructuresImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<FeeStructures>> GetAllFeeStructures()
        {
            var itemList = new List<FeeStructures>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<FeeStructures>("SELECT * FROM FeeStructures ORDER BY ClassId, FeeCategory");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(FeeStructures item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@ClassId", item.ClassId);
                oParameters.Add("@AcademicYearId", item.AcademicYearId);
                oParameters.Add("@TermId", item.TermId);
                oParameters.Add("@FeeCategory", item.FeeCategory);
                oParameters.Add("@Amount", item.Amount);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_FeeStructures", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
