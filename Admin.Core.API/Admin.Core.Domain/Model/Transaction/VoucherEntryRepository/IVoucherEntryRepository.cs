using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Transaction.VoucherEntryRepository
{
    public interface  IVoucherEntryRepository
    {
        Task<int> AddVoucherEntry(VoucherEntryAggregate voucherEntry);
        Task UpdateVoucherEntry(VoucherEntryAggregate voucherEntry);
    }
}
