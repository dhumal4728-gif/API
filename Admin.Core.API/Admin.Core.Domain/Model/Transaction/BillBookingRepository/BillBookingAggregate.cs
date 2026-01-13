using Admin.Core.Domain.Core;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Transaction.BillBookingRepository
{
    public class BillBookingAggregate : BaseEntity
    {
        public long WebTransVoucherId { get; set; }
        public string ModeOfDocument { get; set; }

        public string MRNNumber { get; set; }
        public string DocumentNo { get; set; }
        public string SelectedInvoices { get; set; }
        public string DocumentDate { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public string Remark { get; set; }
        public double TotalGSTAmt { get; set; }
        public double Discount { get; set; }
        public double GrandTotal { get; set; }
        public int CostCenterId { get; set; }
        public int StatusId { get; set; }
        public string FinancialYear { get; set; }
        public int LoginBranchId { get; set; }
        public int TotalCount { get; set; }
        public int TotalRecords { get; set; }
        public string MRNUser { get; set; }
        public string UserName { get; set; }
        public string CreatedOn { get; set; }
        public List<BillBookingDetails> BillBookingDetails { get; set; }        
    }

    public class BillBookingDetails : BaseEntity
    {      
        public int BillBookingId { get; set; }
        public string InvoiceNo { get; set; }
        public string PONo { get; set; }
        public string MRNNumber { get; set; }
        public string UniqueAssetCode { get; set; }
        public int ItemId { get; set; }
        public int totalQty { get; set; }

        public int Qty { get; set; }
        public int DamagedQty { get; set; }

        public int ShortQty { get; set; }
        public double PricePerUnit { get; set; }
        public double Discount { get; set; }
        public double PayAmount { get; set; }
        public double CGST { get; set; }
        public double IGST { get; set; }
        public double UGST { get; set; }
        public double SGST { get; set; }
        public double TotalAmount { get; set; }
        public int StatusId { get; set; }
        public int LedgerId { get; set; }
        public List<BillBookingCostTransaction> BillBookingCostTransaction { get; set; }
    }

    public class BillBookingCostTransaction : BaseEntity
    {
        public int BillBookingId { get; set; }
        public int BillBookingDetailId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }
    }
}
