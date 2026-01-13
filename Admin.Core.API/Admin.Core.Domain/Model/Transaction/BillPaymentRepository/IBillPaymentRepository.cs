using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Transaction.BillPaymentRepository
{
    public interface IBillPaymentRepository
    {
        Task<int> AddBillPayment(BillPaymentAggregate billPayment);
        Task<dynamic> GetPagedBillPaymentList(string searchText, string sortDirection, string sortProperty, string financialYear, int currentPage, int perPage);
        Task<dynamic> GetBillPayment(int id);
    }
}
