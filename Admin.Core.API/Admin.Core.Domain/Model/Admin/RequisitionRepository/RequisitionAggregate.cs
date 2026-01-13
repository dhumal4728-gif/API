using Admin.Core.Domain.Core;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Admin.RequisitionRepository
{
    public class RequisitionAggregate : BaseEntity
    {
        public string PurchaseType { get; set; }
        public string RequisitionDate { get; set; }
        public string RequisitionName { get; set; }
        public string RequisitionDesignation { get; set; }
        public string RequisitionNumber { get; set; }
        public int BranchId { get; set; }
        public string BranchType { get; set; }
        public int StatusId { get; set; }
        public string Remarks { get; set; }
        public string Department { get; set; }
        public string ImagePath { get; set; }
        public int RequestType { get; set; }
        public bool IsFranchisee { get; set; }
        public int UserId { get; set; }
        public List<RequisitionItems> RequisitionItems { get; set; }
    }

    public class RequisitionItems : BaseEntity
    {
        public int RequisitionId { get; set; }
        public string RequisitionNumber { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int Quantity { get; set; }
        public int GMQuantity { get; set; }
        public int ItemId { get; set; }
        public double PerUnitPrice { get; set; }
        public int OpeningStock { get; set; }
        public string RequestType { get; set; }
        public int ApprovalOfficerId { get; set; }
        public int AdminId { get; set; }
        public string AssetCode { get; set; }
        public string UniqueAssetCode { get; set; }
        public string ItemPhotoPath { get; set; }
        public int UserId { get; set; }
        public string ImageName { get; set; }
        public byte[] ImageData { get; set; }
        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string ItemName { get; set; }
        public long ItemStock { get; set; }
        public long BranchStock { get; set; }
    }
}
