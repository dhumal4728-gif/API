using Admin.Core.Domain.Core;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Admin.DispatchRepository
{
    public class DispatchRequestAggregate : BaseEntity
    {
        public int RequisitionId { get; set; }
        public string RequisitionNumber { get; set; }
        public int BranchId { get; set; }
        public int LoginBranchId { get; set; }
        public string DocketGcNumber { get; set; }
        public int StatusId { get; set; }
        public string PurchaseType { get; set; }
        public string Department { get; set; }
        public bool IsMultipleBranchDispatch { get; set; }
        public int RequisitionStatus { get; set; }
        public List<DispatchRequestItem> DispatchRequestItems { get; set; }
    }

    public class DispatchRequestItem : BaseEntity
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
        public long ItemStock { get; set; }
    }
}
