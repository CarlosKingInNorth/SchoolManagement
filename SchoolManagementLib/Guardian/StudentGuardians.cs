using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Guardian
{
    public class StudentGuardians
    {
        public int ID { get; set; }
        public int StudentId { get; set; }
        public int GuardianId { get; set; }

        // Populated by Ps_GetStudentGuardians for display only — ignored on write.
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public string RelationshipType { get; set; }
        public bool IsPrimaryContact { get; set; }
        public int TpMaj { get; set; }
    }
}
