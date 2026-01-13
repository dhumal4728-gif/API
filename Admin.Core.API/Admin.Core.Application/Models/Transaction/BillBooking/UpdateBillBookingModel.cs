using System.Collections.Generic;

namespace Admin.Core.Application.Models.Transaction.BillBooking
{
    public class UpdateBillBookingModel
    {
        public int Id { get; set; }//
        public int WebTransVoucherId { get; set; }
        public string ModeOfDocument { get; set; }
        public string DocumentNo { get; set; }
        public string SelectedInvoices { get; set; }
        public string DocumentDate { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public string Remark { get; set; }//
        public double TotalGSTAmt { get; set; }//
        public double Discount { get; set; }//
        public double GrandTotal { get; set; }//
        public int CostCenterId { get; set; }
        public int StatusId { get; set; }
        public string FinancialYear { get; set; }//
        public int LoginBranchId { get; set; }//
        public int TotalCount { get; set; }
        public int TotalRecords { get; set; }
        public string ModifiedBy { get; set; }//
        public string ModifiedOn { get; set; }//20+1list
        public string CreatedBy { get; set; }

        public string CreatedOn { get; set; }
        public List<UpdateBillBookingDetailsModel> BillBookingDetails { get; set; }
    }

    public class UpdateBillBookingDetailsModel
    {
        public int Id { get; set; }
        public int BillBookingId { get; set; }
        public string InvoiceNo { get; set; }
        public string PONo { get; set; }
        public string MRNNumber { get; set; }
        public string UniqueAssetCode { get; set; }
        public int ItemId { get; set; }
        public int Qty { get; set; }
        public double PricePerUnit { get; set; }
        public double Discount { get; set; }
        public double PayAmount { get; set; }
        public double CGST { get; set; }
        public double IGST { get; set; }
        public double UGST { get; set; }
        public double SGST { get; set; }
        public double TotalAmount { get; set; }
        public int StatusId { get; set; }//17+1list
        //public string FinancialYear { get; set; }
        //public string ModifiedBy { get; set; }
        //public string ModifiedOn { get; set; }
        //public int ItemLedgerId { get; set; }

        //Selected List parameter
        //public int PurchaseOrderId { get; set; }
        //public string ItemName { get; set; }
        //public double DiscountAmount { get; set; }
        //public double ItemAmount { get; set; }
        //public double TotalItemAmount { get; set; }
        //public int Quantity { get; set; }
        //public string OrderNumber { get; set; }
        public List<UpdateBillBookingCostTransactionModel> BillBookingCostTransaction { get; set; }
    }

    public class UpdateBillBookingCostTransactionModel
    {
        public int BillBookingId { get; set; }
        //public int WebTransCostCategoryId { get; set; }
        public int BillBookingDetailId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }//5
    }
}
