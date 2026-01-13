using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.LedgerRepository
{
   public interface ILedgerRepository
    {
        Task Add(LedgerAggregate ledger);
        Task Update(LedgerAggregate ledger);
        Task Delete(int id);
        Task<IEnumerable<dynamic>> GetAll();
        Task<dynamic> Get(int id);
    }

    
}
