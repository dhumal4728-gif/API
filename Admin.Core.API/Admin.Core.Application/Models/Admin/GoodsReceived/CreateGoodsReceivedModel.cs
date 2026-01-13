using System.Collections.Generic;

namespace Admin.Core.Application.Models.Admin.GoodsReceived
{
    public class CreateGoodsReceivedModel
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public int BranchId { get; set; }
        public string OrderNumber { get; set; }
        public string ReceiveOrderDate { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public int Advance { get; set; }
        public string GoodsReceivedBy { get; set; }
        public string GoodsCheckedBy { get; set; }
        public int IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string FinancialYear { get; set; }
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

        public List<CreateGoodsReceivedItemModel> GoodsReceivedItems { get; set; }
        public List<CreateUniqueAssetCodeModel> UniqueItemDetails { get; set; }
    }

    public class CreateGoodsReceivedItemModel
    {
        public int Id { get; set; }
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
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public int DispatchRequestId { get; set; }

    }
}