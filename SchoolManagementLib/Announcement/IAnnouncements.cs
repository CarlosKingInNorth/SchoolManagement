using SchoolManagementLib;

namespace SchoolManagementLib.Announcement
{
    public interface IAnnouncements
    {
        Task<List<Announcements>> GetAllAnnouncements();
        Task<Resultat> GetUpdateResult(Announcements item);
    }
}
