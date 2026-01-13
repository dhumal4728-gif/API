using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Model.Transaction
{
    public class BillPaymentModel
    {
        public BillPaymentModel()
        {
            BillPaymentDetails = new List<BillPaymentDetailsModel>();
        }
        public int Id { get; set; }
        public string ModeOfDocument { get; set; }
        public string DocumentDate { get; set; }
        public string ModeOfPayment { get; set; }
        public string TransactionType { get; set; }
        public string ChequeNo { get; set; }
        public string ChequeDate { get; set; }
        public string ChequeBank { get; set; }
        public double ChequeAmount { get; set; }
        public int ChequeBankLedgerId { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public int VendorLedgerId { get; set; }
        public string Remarks { get; set; }
        public double TotalAmount { get; set; }
        public double GSTAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double PayAmount { get; set; }
        public double BalanceAmount { get; set; }
        public string FinancialYear { get; set; }
        public int LoginBranchId { get; set; }
        public int StatusId { get; set; }
        public int TotalCount { get; set; }
        public int TotalRecords { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public List<BillPaymentDetailsModel> BillPaymentDetails { get; set; }
    }

    public class BillPaymentDetailsModel
    {
        public BillPaymentDetailsModel()
        {
            BillPaymentCostTransaction = new List<BillPaymentCostTransactionModel>();
        }
        public int Id { get; set; }
        public int BillPaymentId { get; set; }
        public int BillBookingId { get; set; }
        public string BillBookingNo { get; set; }
        public double BillAmt { get; set; }
        public double BillPaymentAmt { get; set; }
        public int ChargeHeadId { get; set; }
        public int StatusId { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public List<BillPaymentCostTransactionModel> BillPaymentCostTransaction { get; set; }
    }

    public class BillPaymentCostTransactionModel
    {
        public int BillPaymentId { get; set; }
        public int BillPaymentDetailId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }
    }
}
