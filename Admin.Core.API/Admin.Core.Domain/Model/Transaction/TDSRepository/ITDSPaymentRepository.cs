using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Transaction.TDSRepository
{
    public interface ITDSPaymentRepository
    {
        Task<int> AddTDSPayment(TDSPaymentAggregate tdsPayment);
    }
}
