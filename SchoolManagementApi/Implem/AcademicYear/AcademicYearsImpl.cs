using SchoolManagementLib;
using SchoolManagementLib.AcademicYear;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SchoolManagement.API.DataIntImplem.AcademicYear
{
    public class AcademicYearsImpl : IAcademicYears
    {
        private readonly string connectionString;
        public AcademicYearsImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<AcademicYears>> GetAllAcademicYears()
        {
            var itemList = new List<AcademicYears>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<AcademicYears>("SELECT * FROM AcademicYears ORDER BY StartDate DESC");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(AcademicYears item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@YearName", item.YearName);
                oParameters.Add("@StartDate", item.StartDate);
                oParameters.Add("@EndDate", item.EndDate);
                oParameters.Add("@IsActive", item.IsActive);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_AcademicYears", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}