using Admin.Core.Domain.Core;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Admin.PurchaseOrder
{
    public class PurchaseOrderAggregate : BaseEntity
    {
        public string PurchaseOrderNumber { get; set; }
        public string RefQuotationNumber { get; set; }
        public string PurchaseOrderDate { get; set; }
        public string PurchaseOrderBy { get; set; }
        public int Advance { get; set; }
        public int VendorId { get; set; }
        public string QuotationImagePath { get; set; }
        public double SubTotal { get; set; }
        public double CGST { get; set; }
        public double SGST { get; set; }
        public double UGST { get; set; }
        public double IGST { get; set; } 
        public double Other { get; set; }
        public double Discount { get; set; }
        public double TotalAmount { get; set; }
        public int ApprovalOfficerId { get; set; }
        public int StatusId { get; set; }
        public string Remarks { get; set; }
        public string PORemarks { get; set; }
        public string TermsConditions { get; set; }
        public int LoginUserId { get; set; }
        public bool DiscountPercentOrAmount { get; set; }
        public double DiscountAmount { get; set; }
        public string POType { get; set; }
        public List<PurchaseOrderItems> PurchaseOrderItems { get; set; }

        //Properties used for pagingj
        public string VendorName { get; set; }
    }

    public class PurchaseOrderItems :BaseEntity
    {
        public int PurchaseOrderId { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public double PricePerUnit { get; set; }
        public double CGST { get; set; }
        public double SGST { get; set; }
        public double UGST { get; set; }
        public double IGST { get; set; }
        public double ItemTotal { get; set; }
        public string Remarks { get; set; }
        public string ItemWiseRemark { get; set; }
        public double OtherPerAmount { get; set; }
        public double DiscountPerAmount { get; set; }
    }
}















