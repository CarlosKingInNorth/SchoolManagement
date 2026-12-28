namespace SchoolManagement.ModelData
{
    public class LoggedUserSession
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public string FullName { get; set; } = "";
        public int RoleId { get; set; }
        public string RoleName { get; set; } = "";
        public bool IsLogged { get; set; }
    }
}
