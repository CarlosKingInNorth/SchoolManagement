using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.Exam;
using System.Data;

namespace SchoolManagementApi.Implem.Exam
{
    public class ExamsImpl : IExams
    {
        private readonly string connectionString;
        public ExamsImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Exams>> GetAllExams()
        {
            var itemList = new List<Exams>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<Exams>("SELECT * FROM Exams ORDER BY StartDate DESC");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Exams item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@TermId", item.TermId);
                oParameters.Add("@ExamName", item.ExamName);
                oParameters.Add("@ExamType", item.ExamType);
                oParameters.Add("@StartDate", item.StartDate);
                oParameters.Add("@EndDate", item.EndDate);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Exams", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
