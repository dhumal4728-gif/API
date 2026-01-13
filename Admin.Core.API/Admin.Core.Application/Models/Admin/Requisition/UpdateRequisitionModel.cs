using System.Collections.Generic;

namespace Admin.Core.Application.Models.Admin.Requisition
{
    public class UpdateRequisitionModel
    {
        public int Id { get; set; }
        public string PurchaseType { get; set; }
        public string RequisitionDate { get; set; }
        public string RequisitionName { get; set; }
        public string RequisitionNumber { get; set; }
        public string RequisitionDesignation { get; set; }
        public int BranchId { get; set; }
        public string BranchType { get; set; }
        public int StatusId { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public int TotalCount { get; set; }
        public int TotalRecords { get; set; }
        public string FinancialYear { get; set; }
        public string Department { get; set; }
        public string ImagePath { get; set; }
        public int RequestType { get; set; }
        public bool IsFranchisee { get; set; }
        public int DispatchRequestId { get; set; }
        public string ChallanNumber { get; set; }
        public List<UpdateRequisitionItemModel> RequisitionItems { get; set; }
    }

    public class UpdateRequisitionItemModel
    {
        public int Id { get; set; }
        public int RequisitionId { get; set; }
        public string RequisitionNumber { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int Quantity { get; set; }
        public int GMQuantity { get; set; }
        public int ItemId { get; set; }
        public double PerUnitPrice { get; set; }
        public int OpeningStock { get; set; }
        public string Reason { get; set; }
        public string RequestType { get; set; }
        public int ApprovalOfficerId { get; set; }
        public int AdminId { get; set; }
        public string AssetCode { get; set; }
        public string UniqueAssetCode { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string ItemPhotoPath { get; set; }
        public int UserId { get; set; }
        public int BranchId { get; set; }
        public string ImageName { get; set; }
        public byte[] ImageData { get; set; }
    }
}