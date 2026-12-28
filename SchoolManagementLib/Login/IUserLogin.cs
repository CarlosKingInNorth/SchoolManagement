using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Login
{
    public interface IUserLogin
    {
        Task<UserLoginData> GetAuthentication(UserLoginParam oUserLoginParam);
    }
}
