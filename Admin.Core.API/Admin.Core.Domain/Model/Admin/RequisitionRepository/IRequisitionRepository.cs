using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.RequisitionRepository
{
    public interface IRequisitionRepository
    {
        Task<Tuple<int, string>> AddRequisition(RequisitionAggregate requisition, int branchId, int loginUserId);
        Task UpdateRequisition(RequisitionAggregate requisition);
        Task RemoveRequisition(int id);
        Task<IEnumerable<dynamic>> GetAllRequisition(string financialYear);
        Task<dynamic> GetRequisition(int id);
        Task<dynamic> GetPagedRequisitionList(string searchText, string sortDirection, string sortProperty, string financialYear, int loginBranchId, int currentPage, int perPage);
        Task UpdateGMQuantity(RequisitionAggregate requisition);
    }
}
