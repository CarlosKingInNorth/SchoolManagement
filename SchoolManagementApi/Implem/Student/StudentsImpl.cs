using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.Student;
using System.Data;

namespace SchoolManagementApi.Implem.Student
{
    public class StudentsImpl : IStudents
    {
        private readonly string connectionString;
        public StudentsImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Students>> GetAllStudents()
        {
            var itemList = new List<Students>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<Students>("SELECT * FROM Students ORDER BY LastName, FirstName");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Students item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@StudentCode", item.StudentCode);
                oParameters.Add("@FirstName", item.FirstName);
                oParameters.Add("@LastName", item.LastName);
                oParameters.Add("@DateOfBirth", item.DateOfBirth);
                oParameters.Add("@Gender", item.Gender);
                oParameters.Add("@ClassId", item.ClassId);
                oParameters.Add("@SectionId", item.SectionId);
                oParameters.Add("@AcademicYearId", item.AcademicYearId);
                oParameters.Add("@EnrollmentDate", item.EnrollmentDate);
                oParameters.Add("@Status", item.Status);
                oParameters.Add("@PhotoUrl", item.PhotoUrl);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Students", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
