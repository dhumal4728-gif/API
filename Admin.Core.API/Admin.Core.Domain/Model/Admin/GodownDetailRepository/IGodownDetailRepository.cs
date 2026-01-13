using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.GodownDetailRepository
{
    public interface IGodownDetailRepository
    {
        Task AddGodownDetails(GodownDetailAggregate model, string godownTransactionType);
        Task GetAddReplaceGodownAdminApprovale(GodownDetailAggregate model);
        Task UpdateGodownDetails(GodownDetailAggregate model);
        Task GodownOwnerApprovel(GodownDetailAggregate model);
        Task<dynamic> SaveGodownRentPaymentDetails(BranchRentPaymentModel model);
        Task<dynamic> GetAllGodownDetails();
        Task<dynamic> GetGodownDetailsList();
        Task<dynamic> GetGodownReplacementList();
        Task<dynamic> GetReplaceGodownBranch();
        Task<dynamic> GetGodownOwnerDetailsList (int roleid);
        Task<dynamic> GetGodownOwnerDetailsListById(int branchid);
        Task<dynamic> GetReplaceGodownRoomType(int branchId);
        
        Task <dynamic>  CheckIfGodownRequestExists(int branchId, int roomTypeId, int replacementGodownId);
        Task<dynamic> GetBranchRoomDetailsByType(int branchId, int roomTypeId, int godownId);
        Task<dynamic> GetGodownRoomReplacementList(Pagination pagination);
        Task<dynamic> AddReplaceGoDownPaging(string user, int branchId);
        Task<dynamic>  GetAddReplacementGodownListById(int branchId, int godownId);
        Task<dynamic> GetAccountReleaseRentPayment(string financialYear);
        Task<dynamic> GodownReplacementGMApprovalList(string loginId); 
        Task<dynamic> ApproveReplacementGodown(int godownId);

        Task<dynamic> GetGodownOwnerMasterData();
        Task<dynamic> GetAdminGOdownMaster(int godownId);
        Task<dynamic> GetNewBranchMultipleOwnerMaster(string owners);
        Task<dynamic> InsertGodownRentPaymentStatus(List<InsertPaymentStatusModel> model);
        Task<dynamic> RentAccountEffectPush(int RentPaymentStatusId);  
        Task<dynamic> InsertGodownAccountRentPaymentDoneStatus(List<InsertPaymentStatusModel> model);
        Task<dynamic> GetGodownMasterListForEdit();


         
    }
}
