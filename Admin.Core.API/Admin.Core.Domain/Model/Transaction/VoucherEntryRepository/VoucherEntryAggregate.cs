using Admin.Core.Domain.Core;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Transaction.VoucherEntryRepository
{
    public class VoucherEntryAggregate : BaseEntity
    {
        public string VoucherCode { get; set; }
        public string VoucherDate { get; set; }
        public int VoucherTypeId { get; set; }
        public string refNo { get; set; }
        public string bookingNo { get; set; }
        public string ChequeNo { get; set; }
        public string ChequeDate { get; set; }
        public int BranchId { get; set; }
        public string Narration { get; set; }
        public string InFavour { get; set; }
        public string Remarks { get; set; }
        public int FinanceApprovalId { get; set; }
        public string FinanceApprovalDate { get; set; }
        public int LoginBranchId { get; set; }
        public int StatusId { get; set; }
        public double Amount { get; set; }
        public string AccessKey { get; set; }
        public long WebTransVoucherId { get; set; }
        public List<VoucherEntryDetails> VoucherEntryDetails { get; set; }        
    }

    public class VoucherEntryDetails : BaseEntity
    {      
        public int VoucherEntryId { get; set; }
        public string VoucherCode { get; set; }
        public int LedgerId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }
        public int FinanceApprovalId { get; set; }
        public string FinanceApprovalDate { get; set; }
        public int StatusId { get; set; }
        public List<VoucherCostTransaction> VoucherCostTransaction { get; set; }
    }

    public class VoucherCostTransaction : BaseEntity
    {
        public int VoucherEntryId { get; set; }
        public int VoucherDetailId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }
    }

}
