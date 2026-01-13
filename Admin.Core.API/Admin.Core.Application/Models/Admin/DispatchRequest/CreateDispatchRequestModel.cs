using System.Collections.Generic;

namespace Admin.Core.Application.Models.Admin.DispatchRequest
{
    public class CreateDispatchRequestModel
    {
        public string PurchaseType { get; set; }
        public int RequisitionId { get; set; }
        public string RequisitionNumber { get; set; }
        public int BranchId { get; set; }
        public int LoginBranchId { get; set; }
        public string DocketGcNumber { get; set; }
        public int ApprovedBy { get; set; }
        public int StatusId { get; set; }
        public string Remarks { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string FinancialYear { get; set; }
        public string Department { get; set; }
        public bool IsMultipleBranchDispatch { get; set; }
        public int RequisitionStatus { get; set; }
        public string ChallanNumber { get; set; }
        public List<CreateDispatchRequestItemModel> DispatchRequestItems { get; set; }
    }

    public class CreateDispatchRequestItemModel
    {
        public int DispatchRequestId { get; set; }
        public string AssetCode { get; set; }
        public string UniqueAssetCode { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public int StatusId { get; set; }
        public int OrderQuantity { get; set; }
        public int DispatchQuantity { get; set; }
        public string Remarks { get; set; }
        public int RequestType { get; set; }
        public string ChallanNumber { get; set; }
        public bool IsChallanPrinted { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
}
