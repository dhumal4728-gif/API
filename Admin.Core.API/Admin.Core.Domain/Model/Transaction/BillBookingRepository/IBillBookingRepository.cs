using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Transaction.BillBookingRepository
{
    public interface  IBillBookingRepository
    {
        Task<int> AddBillBooking(BillBookingAggregate billBooking);
        Task UpdateBillBookingDetails(BillBookingAggregate billBooking);
        Task<dynamic> GetPagedBillBookingList(string searchText, string sortDirection, string sortProperty, string financialYear, int currentPage, int perPage);
        Task<dynamic> GetBillBooking(int id);
    }
}
