using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.PurchaseOrder
{
    public interface IPurchaseOrderRepository 
    {
        Task<int> Add(PurchaseOrderAggregate purchase);
        Task Update(PurchaseOrderAggregate purchase);
        Task Delete(int id);
        Task<IEnumerable<dynamic>> GetAll(string financialYear);
        Task<dynamic> GetPagedPurchaseOrderList(string searchText, string sortDirection, string sortProperty, string financialYear,string createdBy, int currentPage, int perPage);
        Task<dynamic> Get(int id);
        Task<IEnumerable<dynamic>> GetPurchaseOrderNumber(string createdBy);
        Task<IEnumerable<dynamic>> GetPurchaseApprovalListQuery(int approvalOfficerId);
        Task<dynamic> GetPurchaseApprovalDetailsQuery(int purchaseOrderId, string mode);
        Task UpdateApproveRejectPO(int purchaseorderId, int status, string remarks, string modifiedBy);


    }
}
