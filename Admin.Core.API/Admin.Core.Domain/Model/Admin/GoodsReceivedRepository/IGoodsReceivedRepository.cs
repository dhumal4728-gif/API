using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.GoodsReceivedRepository
{
    public interface IGoodsReceivedRepository
    {
        Task Add(GoodsReceivedAggregate model);
        Task<IEnumerable<dynamic>> GetAll(string financialYear);
        Task<dynamic> GetPagedGoodsReceivedList(string mode,string searchText, string sortDirection, string sortProperty, int loginBranchId ,string financialYear, string createdBy, int currentPage, int perPage);
    }
}
