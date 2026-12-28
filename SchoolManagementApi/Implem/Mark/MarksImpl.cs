using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.Mark;
using System.Data;

namespace SchoolManagementApi.Implem.Mark
{
    public class MarksImpl : IMarks
    {
        private readonly string connectionString;
        public MarksImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Marks>> GetMarks(int? assessmentId = null, int? studentId = null, int? examId = null)
        {
            var itemList = new List<Marks>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@AssessmentId", assessmentId);
                oParameters.Add("@StudentId", studentId);
                oParameters.Add("@ExamId", examId);

                var vList = await oCon.QueryAsync<Marks>(
                    "Ps_GetMarks", oParameters, commandType: CommandType.StoredProcedure);
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Marks item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@AssessmentId", item.AssessmentId);
                oParameters.Add("@StudentId", item.StudentId);
                oParameters.Add("@MarksObtained", item.MarksObtained);
                oParameters.Add("@Remarks", item.Remarks);
                oParameters.Add("@EnteredByStaffId", item.EnteredByStaffId);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Marks", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
