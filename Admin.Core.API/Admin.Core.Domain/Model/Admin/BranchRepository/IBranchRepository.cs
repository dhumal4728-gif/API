using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.BranchRepository
{
    public interface IBranchRepository
    {
        Task Add(BranchAggregate user);
        Task Update(BranchAggregate user);
        Task Remove(int id, string modifiedBy);
        Task<IEnumerable<dynamic>> GetAll(CancellationToken cancellationToken = default(CancellationToken));
        Task<dynamic> Get(int id, CancellationToken cancellationToken = default(CancellationToken));
        Task<dynamic> PagingBranch(Pagination pagination);
    }
}
