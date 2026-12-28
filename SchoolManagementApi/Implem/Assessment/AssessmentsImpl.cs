using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.Assessment;
using System.Data;

namespace SchoolManagementApi.Implem.Assessment
{
    public class AssessmentsImpl : IAssessments
    {
        private readonly string connectionString;
        public AssessmentsImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Assessments>> GetAllAssessments()
        {
            var itemList = new List<Assessments>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<Assessments>("SELECT * FROM Assessments ORDER BY AssessmentDate DESC");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Assessments item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@ExamId", item.ExamId);
                oParameters.Add("@SubjectId", item.SubjectId);
                oParameters.Add("@ClassId", item.ClassId);
                oParameters.Add("@MaxMarks", item.MaxMarks);
                oParameters.Add("@AssessmentDate", item.AssessmentDate);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Assessments", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
