using System.Collections.Generic;

namespace Admin.Core.Application.Models.Admin.Quotation
{
    public class CreateQuotationModel
    {
        public int VendorId { get; set; }
        public string VendorQuotationNo { get; set; }
        public string QuotationDate { get; set; }
        public string QuotationNumber { get; set; }
        public string QuotationImagePath { get; set; }
        public double SubTotal { get; set; }
        public double CGST { get; set; }
        public double SGST { get; set; }
        public double UGST { get; set; }
        public double IGST { get; set; } 
        public double Other { get; set; }
        public double TotalAmount { get; set; }
        public string QuotationFromDate { get; set; }
        public string QuotationToDate { get; set; }
        public string Remarks { get; set; }
        public string TermsCondition { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string FinancialYear { get; set; }
        public List<CreateQuotationItemModel> QuotationItems { get; set; }
    }

    public class CreateQuotationItemModel
    {
        public int QuotationId { get; set; }
        public string QuotationNumber { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public string HSNCode { get; set; }
        public int Quantity { get; set; }
        public double PerUnitPrice { get; set; }
        public double ItemTotal { get; set; }
        public double CGST { get; set; }
        public double SGST { get; set; }
        public double UGST { get; set; }
        public double IGST { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
}
