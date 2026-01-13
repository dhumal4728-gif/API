using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.AreaRepository
{
    public interface IAreaRepository
    {
        Task Add(AreaAggregate area);
        Task Update(AreaAggregate area);
        Task Remove(int id, string modifiedBy);
        Task<dynamic> Get(int id, CancellationToken cancellationToken);
        Task<IEnumerable<dynamic>> GetAll(CancellationToken cancellationToken);
        Task<IEnumerable<dynamic>> GetDesignationItemlist(CancellationToken cancellationToken);
    }
}
