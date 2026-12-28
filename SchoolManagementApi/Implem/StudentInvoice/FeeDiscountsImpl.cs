using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.StudentInvoice;
using System.Data;

namespace SchoolManagementApi.Implem.StudentInvoice
{
    public class FeeDiscountsImpl : IFeeDiscounts
    {
        private readonly string connectionString;
        public FeeDiscountsImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<FeeDiscounts>> GetFeeDiscounts(int invoiceId)
        {
            var itemList = new List<FeeDiscounts>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@InvoiceId", invoiceId);

                var vList = await oCon.QueryAsync<FeeDiscounts>(
                    "Ps_GetFeeDiscounts", oParameters, commandType: CommandType.StoredProcedure);
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(FeeDiscounts item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@InvoiceId", item.InvoiceId);
                oParameters.Add("@DiscountType", item.DiscountType);
                oParameters.Add("@Amount", item.Amount);
                oParameters.Add("@Reason", item.Reason);
                oParameters.Add("@ApprovedByStaffId", item.ApprovedByStaffId);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_FeeDiscounts", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
