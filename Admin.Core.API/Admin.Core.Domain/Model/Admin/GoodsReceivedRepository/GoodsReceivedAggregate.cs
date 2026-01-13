using Admin.Core.Domain.Core;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Admin.GoodsReceivedRepository
{
    public class GoodsReceivedAggregate : BaseEntity
    {
        public int VendorId { get; set; }
        public int BranchId { get; set; }
        public string OrderNumber { get; set; }
        public string ReceiveOrderDate { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public int Advance { get; set; }
        public string GoodsReceivedBy { get; set; }
        public string GoodsCheckedBy { get; set; }
        public double SubTotal { get; set; }
        public double CGST { get; set; }
        public double SGST { get; set; }
        public double UGST { get; set; }
        public double IGST { get; set; }

        public double Other { get; set; }
        public double TotalAmount { get; set; }
        public double POInvAmt { get; set; }
        public double ActualInvoiceAmt { get; set; }
        public string MaterialReceivedNumber { get; set; }
        public double Discount { get; set; }
        public double DiscountAmount { get; set; }
        public bool DiscountPercentOrAmount { get; set; }
        public int DispatchRequestId { get; set; }
        public List<GoodsReceivedItems> GoodsReceivedItems { get; set; }
        public List<UniqueAssetCodeAggregate> UniqueItemDetails { get; set; }
    }

    public class GoodsReceivedItems : BaseEntity
    {
        public int MaterialReceivedId { get; set; }
        public string MaterialReceivedNumber { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public float PerUnitPrice { get; set; }
        public long TotalQty { get; set; }
        public long ReceivedQty { get; set; }
        public long DamagedQty { get; set; }
        public long ShortQty { get; set; }
        public int StatusId { get; set; }
        public int DiscountPerAmount { get; set; }
        public int OtherPerAmount { get; set; }
        public string Remarks { get; set; }
    }

    public class UniqueAssetCodeAggregate : BaseEntity
    {
        public string UniqueAssetCode { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public string ItemCode { get; set; }
        public long TotalQty { get; set; }
        public long ReceivedQty { get; set; }
        public long ShortQty { get; set; }
        public long DamagedQty { get; set; }
        public string SerialNo { get; set; }
        public bool IsUnderWarranty { get; set; }
        public string WarrantyFromDate { get; set; }
        public string WarrantyToDate { get; set; }
        public string AdditionalInfo { get; set; }
    }
}
