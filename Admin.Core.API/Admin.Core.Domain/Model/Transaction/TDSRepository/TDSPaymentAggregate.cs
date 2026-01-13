using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Transaction.TDSRepository
{
    public class TDSPaymentAggregate : BaseEntity
    {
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
        public int BillBookingId { get; set; }
        public string BillBookingNo { get; set; }
        public double BillBookingAmount { get; set; }
        public double TDSAmount { get; set; }
        public double BillPaymentAmount { get; set; }
        public string FinancialYear { get; set; }
        public int LoginBranchId { get; set; }
        public int StatusId { get; set; }

    }

}
