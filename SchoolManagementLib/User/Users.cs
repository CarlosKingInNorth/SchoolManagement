using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.User
{
    public class Users
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public int? StaffId { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public int TpMaj { get; set; }

        // Transient — not a DB column. Bound by the "New Password" field
        // in the form; UsersBase hashes it into PasswordHash before saving.
        public string NewPassword { get; set; } = string.Empty;
    }
}
