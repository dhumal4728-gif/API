using Admin.Core.Domain.Core;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Transaction.BillPaymentRepository
{
    public class BillPaymentAggregate : BaseEntity
    {
        public string ModeOfDocument { get; set; }
        public string BillPaymentNo { get; set; }
        public string DocumentDate { get; set; }
        public string ModeOfPayment { get; set; }
        public string TransactionType { get; set; }
        public string ChequeNo { get; set; }
        public string ChequeDate { get; set; }
        public string ChequeBank { get; set; }
        public double ChequeAmount { get; set; }
        public int ChequeBankLedgerId { get; set; }
        public int VendorId { get; set; }
        public int VendorLedgerId { get; set; }
        public string Remarks { get; set; }
        public double TotalAmount { get; set; }
        public double GSTAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double PayAmount { get; set; }
        public double BalanceAmount { get; set; }
        public int LoginBranchId { get; set; }
        public int StatusId { get; set; }
        public List<BillPaymentDetails> BillPaymentDetails { get; set; }        
    }

    public class BillPaymentDetails : BaseEntity
    {      
        public int BillPaymentId { get; set; }
        public int BillBookingId { get; set; }
        public string BillBookingNo { get; set; }
        public double BillAmt { get; set; }
        public double BillPaymentAmt { get; set; }
        public int ChargeHeadId { get; set; }
        public int StatusId { get; set; }
        public List<BillPaymentCostTransaction> BillPaymentCostTransaction { get; set; }
    }

    public class BillPaymentCostTransaction : BaseEntity
    {
        public int BillPaymentId { get; set; }
        public int BillPaymentDetailId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }
    }
}
