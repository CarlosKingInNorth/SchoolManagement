using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Timetables
{
    public class Timetable
    {
        public int ID { get; set; }
        public int ClassId { get; set; }
        public int? SectionId { get; set; }
        public int SubjectId { get; set; }
        public int StaffId { get; set; }
        public int? RoomId { get; set; }
        public int TermId { get; set; }
        public byte DayOfWeek { get; set; } = 1; // 1=Monday ... 7=Sunday
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public int TpMaj { get; set; }
    }
}
