using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.StudentInvoice;
using System.Data;

namespace SchoolManagementApi.Implem.StudentInvoice
{
    public class FeePaymentsImpl : IFeePayments
    {
        private readonly string connectionString;
        public FeePaymentsImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<FeePayments>> GetAllFeePayments()
        {
            var itemList = new List<FeePayments>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@InvoiceId", null);
                oParameters.Add("@StudentId", null);

                var vList = await oCon.QueryAsync<FeePayments>(
                    "Ps_GetFeePayments", oParameters, commandType: CommandType.StoredProcedure);
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(FeePayments item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@InvoiceId", item.InvoiceId);
                oParameters.Add("@Amount", item.Amount);
                oParameters.Add("@PaymentMethod", item.PaymentMethod);
                oParameters.Add("@ReferenceNumber", item.ReferenceNumber);
                oParameters.Add("@ReceivedByStaffId", item.ReceivedByStaffId);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_FeePayments", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
