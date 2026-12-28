namespace SchoolManagementLib.Announcement
{
    public class Announcements
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string AudienceType { get; set; } = "AllParents";
        public int? ClassId { get; set; }
        public DateTime? PublishedAt { get; set; }
        public int? CreatedByStaffId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TpMaj { get; set; }
    }
}
