using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.Transaction.TDSPayment
{
    public class TDSPaymentModel
    {
        public int Id { get; set; }
        public string TDSPaymentDate { get; set; }
        public string ModeOfDocument { get; set; }
        public string TDSPaymentNo { get; set; }
        public string WebTransVoucherId { get; set; }
        public string DocumentDate { get; set; }
        public string TransactionType { get; set; }
        public int TDSLedgerId { get; set; }
        public int VendorId { get; set; }
        public int VendorLedgerId { get; set; }
        public string TDSRemarks { get; set; }
        public double BillBookingAmount { get; set; }
        public double TDSAmount { get; set; }
        public int BillBookingId { get; set; }
        public string BillBookingNo { get; set; }
        public double BillPaymentAmount { get; set; }
        public string FinancialYear { get; set; }
        public int LoginBranchId { get; set; }
        public int StatusId { get; set; }
        public int TotalCount { get; set; }
        public int TotalRecords { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }
}
