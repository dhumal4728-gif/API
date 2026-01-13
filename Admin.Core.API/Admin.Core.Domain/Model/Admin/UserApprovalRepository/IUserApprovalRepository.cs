using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.UserApprovalRepository
{
    public interface IUserApprovalRepository
    {
        Task Add(UserApprovalAggregate userApproval);
        Task Update(UserApprovalAggregate userApproval);
        Task<dynamic> Get(int id, int branchId);
        Task Remove(int id);
    }
}
