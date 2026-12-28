using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.Room
{
    public interface IRooms
    {
        Task<List<Rooms>> GetAllRooms();
        Task<Resultat> GetUpdateResult(Rooms item);
    }
}
