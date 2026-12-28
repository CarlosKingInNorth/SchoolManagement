using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.StudentInvoice;
using System.Data;

namespace SchoolManagementApi.Implem.StudentInvoice
{
    public class InvoiceLinesImpl : IInvoiceLines
    {
        private readonly string connectionString;
        public InvoiceLinesImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<InvoiceLines>> GetInvoiceLines(int invoiceId)
        {
            var itemList = new List<InvoiceLines>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@InvoiceId", invoiceId);

                var vList = await oCon.QueryAsync<InvoiceLines>(
                    "Ps_GetInvoiceLines", oParameters, commandType: CommandType.StoredProcedure);
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(InvoiceLines item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@InvoiceId", item.InvoiceId);
                oParameters.Add("@FeeStructureId", item.FeeStructureId);
                oParameters.Add("@Description", item.Description);
                oParameters.Add("@Amount", item.Amount);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_InvoiceLines", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
