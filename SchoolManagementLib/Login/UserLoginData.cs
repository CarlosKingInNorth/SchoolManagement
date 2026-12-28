using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Login
{
    public class UserLoginData
    {
        public int ID { get; set; } = 0;
        public string Username { get; set; } = "";
        public int RoleId { get; set; } = 0;
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public bool IsActive { get; set; } = false;
        public bool Connected { get; set; } = false;
        public bool Enabled { get; set; } = false;
        public string RoleName { get; set; } = "";
        public string Response { get; set; } = "";
    }
}
