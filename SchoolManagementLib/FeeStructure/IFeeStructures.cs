using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolManagementLib.FeeStructure
{
    public interface IFeeStructures
    {
        Task<List<FeeStructures>> GetAllFeeStructures();
        Task<Resultat> GetUpdateResult(FeeStructures item);
    }
}
