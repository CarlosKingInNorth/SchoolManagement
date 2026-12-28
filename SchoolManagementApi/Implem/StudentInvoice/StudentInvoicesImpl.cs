using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.StudentInvoice;
using System.Data;

namespace SchoolManagementApi.Implem.StudentInvoice
{
    public class StudentInvoicesImpl : IStudentInvoices
    {
        private readonly string connectionString;
        public StudentInvoicesImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<StudentInvoices>> GetAllStudentInvoices()
        {
            var itemList = new List<StudentInvoices>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                // Ps_GetStudentInvoices computes Balance server-side — the list here
                // is a straight pass-through of whatever that proc returns, so the
                // balance shown always matches what Ps_FeePayments used to auto-close.
                var oParameters = new DynamicParameters();
                oParameters.Add("@StudentId", null);
                oParameters.Add("@TermId", null);
                oParameters.Add("@Status", null);

                var vList = await oCon.QueryAsync<StudentInvoices>(
                    "Ps_GetStudentInvoices", oParameters, commandType: CommandType.StoredProcedure);
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(StudentInvoices item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@StudentId", item.StudentId);
                oParameters.Add("@TermId", item.TermId);
                oParameters.Add("@InvoiceDate", item.InvoiceDate);
                oParameters.Add("@DueDate", item.DueDate);
                oParameters.Add("@Status", item.Status);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_StudentInvoices", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
