using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.Transaction.VoucherEntry
{
    public class CreateVoucherEntryModel
    {
        public int Id { get; set; }
        //public bool IsActive { get; set; }
        public string VoucherCode { get; set; }
        public string VoucherDate { get; set; }
        public int VoucherTypeId { get; set; }
        //public string VoucherType { get; set; }
        public string refNo { get; set; }
        public string bookingNo { get; set; }
        public string ChequeNo { get; set; }
        public string ChequeDate { get; set; }
        public int BranchId { get; set; }
        //public string BranchName { get; set; }
        public string Narration { get; set; }
        public string InFavour { get; set; }
        public string Remarks { get; set; }
        //public string FinancialYear { get; set; }
        public int FinanceApprovalId { get; set; }
        public string FinanceApprovalDate { get; set; }
        public int LoginBranchId { get; set; }
        public int StatusId { get; set; }
        public double Amount { get; set; }
        //public int TotalCount { get; set; }
        //public int TotalRecords { get; set; }
        //public string CreatedBy { get; set; }
        //public string CreatedOn { get; set; }
        public string AccessKey { get; set; }
        //public string DocumentName { get; set; }
        public long WebTransVoucherId { get; set; }
        public List<CreateVoucherEntryDetailsModel> VoucherEntryDetails { get; set; }
    }

    public class CreateVoucherEntryDetailsModel
    {
        public int Id { get; set; }
        public int VoucherEntryId { get; set; }
        public string VoucherCode { get; set; }
        public int LedgerId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }
        public int FinanceApprovalId { get; set; }
        public string FinanceApprovalDate { get; set; }
        public int StatusId { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public List<CreateVoucherCostTransactionModel> VoucherCostTransaction { get; set; }
    }

    public class CreateVoucherCostTransactionModel
    {
        public int Id { get; set; }
        public int VoucherEntryId { get; set; }
        public int VoucherDetailId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }
        public long WebTransCostCategoryId { get; set; }
    }
}
