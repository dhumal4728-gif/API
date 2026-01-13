using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.DispatchRepository
{
    public interface IDispatchRequestRepository
    {
        Task Add(DispatchRequestAggregate model);
        Task<dynamic> GetPagedDispatchRequestList(string searchText, string sortDirection, string sortProperty, string financialYear, string adminRoleId, int currentPage, int perPage);
    }
}
