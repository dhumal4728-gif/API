using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.AcessClassRepository
{
    public interface IUserBranchAssignRepository
    {
        Task Add(UserBranchAssignAggregate model);
        Task Update(UserBranchAssignAggregate model);
        Task Remove(int id);
        Task<dynamic> Get(int id);
        Task<IEnumerable<dynamic>> GetAll();
        Task<IEnumerable<dynamic>> Paging(Pagination pagination);
    }
}
