namespace Admin.Core.Application.Models.Admin.DispatchRequest
{
    public class UpdateDispatchRequestStatusModel
    {
        public int DispatchRequestId { get; set; }
        public string AssetCode { get; set; }
        public string UniqueAssetCode { get; set; }
        public int RequisitionId { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int BranchId { get; set; }
        public string DocketGcNumber { get; set; }
        public string PurchaseType { get; set; }
        public int ItemId { get; set; }
        public int StatusId { get; set; }
        public int DispatchQuantity { get; set; }
        public string ModifiedBy { get; set; }

    }
}