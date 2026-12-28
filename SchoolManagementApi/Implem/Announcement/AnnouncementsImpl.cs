using Dapper;
using Microsoft.Data.SqlClient;
using SchoolManagementLib;
using SchoolManagementLib.Announcement;
using System.Data;

namespace SchoolManagementApi.Implem.Announcement
{
    public class AnnouncementsImpl : IAnnouncements
    {
        private readonly string connectionString;
        public AnnouncementsImpl(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ApiConnection")!;
        }

        public async Task<List<Announcements>> GetAllAnnouncements()
        {
            var itemList = new List<Announcements>();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();
                var vList = await oCon.QueryAsync<Announcements>(
                    "SELECT * FROM Announcements ORDER BY ISNULL(PublishedAt, CreatedAt) DESC");
                if (vList != null && vList.Count() > 0) itemList = vList.ToList();
            }
            return itemList;
        }

        public async Task<Resultat> GetUpdateResult(Announcements item)
        {
            var oResult = new Resultat();
            using (IDbConnection oCon = new SqlConnection(connectionString))
            {
                if (oCon.State == ConnectionState.Closed) oCon.Open();

                var oParameters = new DynamicParameters();
                oParameters.Add("@ID", item.ID);
                oParameters.Add("@Title", item.Title);
                oParameters.Add("@Body", item.Body);
                oParameters.Add("@AudienceType", item.AudienceType);
                oParameters.Add("@ClassId", item.ClassId);
                oParameters.Add("@PublishedAt", item.PublishedAt);
                oParameters.Add("@CreatedByStaffId", item.CreatedByStaffId);
                oParameters.Add("@TpMaj", item.TpMaj);

                var vRecord = await oCon.QueryAsync<Resultat>("Ps_Announcements", oParameters, commandType: CommandType.StoredProcedure);
                if (vRecord != null && vRecord.Count() > 0) oResult = vRecord.FirstOrDefault();
            }
            return oResult;
        }
    }
}
