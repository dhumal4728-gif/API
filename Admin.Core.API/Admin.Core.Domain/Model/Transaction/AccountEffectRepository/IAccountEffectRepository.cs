using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Admin.Core.Domain.Model.Transaction.AccountEffectRepository
{
    public interface IAccountEffectRepository
    {
        Task AddAccountEffect(List<AccountEffectAggregate> accountEffect);
        Task<List<AccountEffectAggregate>> GetAllTransactionDetails(int transactionId, string documentType);
    }
}
