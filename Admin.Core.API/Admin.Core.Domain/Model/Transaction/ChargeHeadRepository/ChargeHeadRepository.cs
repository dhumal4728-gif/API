using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Transaction.ChargeHeadRepository
{ 
    public interface IChargeHeadRepository
    {
        Task AddChargeHead(ChargeHeadAggregate chargeHead);
        Task UpdateChargeHead(ChargeHeadAggregate chargeHead);
        Task<dynamic> Get(int id);


    }
}
