using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.StaffAttendances
{
    public class StaffAttendance
    {
        public int ID { get; set; }
        public int StaffId { get; set; }
        public DateTime AttendanceDate { get; set; } = DateTime.Today;
        public string Status { get; set; } = "Present";
        public TimeOnly? CheckInTime { get; set; }
        public TimeOnly? CheckOutTime { get; set; }
        public string? Remarks { get; set; }
        public int TpMaj { get; set; }

        // Populated by Ps_GetStaffAttendance for display only — ignored on write.
        public string StaffName { get; set; }
        public string? RoleName { get; set; }
    }
}
