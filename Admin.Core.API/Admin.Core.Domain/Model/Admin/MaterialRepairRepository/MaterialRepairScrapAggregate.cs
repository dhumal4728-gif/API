using Admin.Core.Domain.Core;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Admin.MaterialRepairRepository
{
    public class MaterialRepairScrapAggregate : BaseEntity
    {
        public int BranchId { get; set; }
        public int RequisitionId { get; set; }
        public string RequisitionNumber { get; set; }
        public string InvoiceNo { get; set; }
        public float InvoiceAmount { get; set; }
        public string InvoiceDate { get; set; }
        public string InvoiceFilePath { get; set; }
        public int StatusId { get; set; }
        public List<MaterialRepairScrapItemAggregate> Items { get; set; }
    }

    public class MaterialRepairScrapItemAggregate: BaseEntity
    {
        public int MaterialRepairScrapId { get; set; }
        public int VendorId { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public string AssetCode { get; set; }
        public string UniqueAssetCode { get; set; }
        public string RepairingCode { get; set; }
        public string RepairingDate { get; set; }
        public string InvoiceNo { get; set; }
        public float InvoiceAmount { get; set; }
        public string InvoiceDate { get; set; }
        public int StatusId { get; set; }
        public bool IsRequestFromReplacement { get; set; }
        public int MaterialReplacementRequestId { get; set; }
        public int RequisitionId { get; set; }
    }
}
