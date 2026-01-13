using Admin.Core.Domain.Core;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.BranchStockRepository
{
    public interface IBranchStockRepository
    {
        Task Add(BranchStockAggregate branchStock);
        Task Update(BranchStockAggregate user);
        Task<dynamic> GetBranchStockById(int id);
        Task<IEnumerable<dynamic>> GetPagedBranchStockList(Pagination pagination);
    }
}
