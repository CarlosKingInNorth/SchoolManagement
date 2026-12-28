using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.Guardian;
using System.Data;

namespace SchoolManagementApi.Implem.Guardian
{
    public class StudentGuardiansImpl : IStudentGuardians
    {
        private readonly string connectionString;
        public StudentGuardiansImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<StudentGuardians>> GetStudentGuardians(int studentId)
        {
            var itemList = new List<StudentGuardians>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@StudentId", studentId);

                var vList = await oCon.QueryAsync<StudentGuardians>(
                    "Ps_GetStudentGuardians", oParameters, commandType: CommandType.StoredProcedure);
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(StudentGuardians item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@StudentId", item.StudentId);
                oParameters.Add("@GuardianId", item.GuardianId);
                oParameters.Add("@RelationshipType", item.RelationshipType);
                oParameters.Add("@IsPrimaryContact", item.IsPrimaryContact);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_StudentGuardians", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
