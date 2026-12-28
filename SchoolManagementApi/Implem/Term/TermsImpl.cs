using SchoolManagementLib;
using SchoolManagementLib.Term;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SchoolManagement.API.DataIntImplem.Term
{
    public class TermsImpl : ITerms
    {
        private readonly string connectionString;
        public TermsImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Terms>> GetAllTerms()
        {
            var itemList = new List<Terms>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<Terms>("SELECT * FROM Terms ORDER BY StartDate DESC");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Terms item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@AcademicYearId", item.AcademicYearId);
                oParameters.Add("@TermName", item.TermName);
                oParameters.Add("@StartDate", item.StartDate);
                oParameters.Add("@EndDate", item.EndDate);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Terms", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}