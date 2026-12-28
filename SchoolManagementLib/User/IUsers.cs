using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.User
{
    public interface IUsers
    {
        Task<List<Users>> GetAllUsers();
        Task<Resultat> GetUpdateResult(Users item);
    }
}
