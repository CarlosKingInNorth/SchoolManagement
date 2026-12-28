using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.Subject;
using System.Data;

namespace SchoolManagementApi.Implem.Subject
{
    public class SubjectsImpl : ISubjects
    {
        private readonly string connectionString;
        public SubjectsImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Subjects>> GetAllSubjects()
        {
            var itemList = new List<Subjects>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<Subjects>("SELECT * FROM Subjects ORDER BY SubjectName");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Subjects item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@SubjectName", item.SubjectName);
                oParameters.Add("@SubjectCode", item.SubjectCode);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Subjects", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
