using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.SchoolProfiles
{
    public class SchoolProfile
    {
        public int ID { get; set; }
        public string SchoolName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string LogoUrl { get; set; }

        public int TpMaj { get; set; }
    }
}
