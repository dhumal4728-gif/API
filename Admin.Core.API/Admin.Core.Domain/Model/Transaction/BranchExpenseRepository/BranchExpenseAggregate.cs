using Admin.Core.Domain.Core;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Transaction.BranchExpenseRepository
{
    public class BranchExpenseAggregate : BaseEntity
    {
        public string DocumentNo { get; set; }
        public string DocumentDate { get; set; }
        public string ExpenseMode { get; set; }
        public int VoucherType { get; set; }
        public string InvoiceNo { get; set; }
        public int VendorId { get; set; }
        public int BranchId { get; set; }
        public string Remarks { get; set; }
        public string FinancialYear { get; set; }
        public int LoginBranchId { get; set; }
        public int AdminApprovalId { get; set; }
        public string AdminApprovalDate { get; set; }
        public int StatusId { get; set; }
        public long WebTransVoucherId { get; set; }
        public List<BranchExpenseDetails> BranchExpenseDetails { get; set; }

    }
    public class BranchExpenseDetails : BaseEntity
    {
        public int BranchExpenseId { get; set; }
        public string BillDate { get; set; }
        public string DocumentNo { get; set; }
        public string RequesitionNo { get; set; }
        public int ChargeheadId { get; set; }
        public double Amount { get; set; }
        public int AdminApprovalId { get; set; }
        public string AdminApprovalDate { get; set; }
        public string ExpenseDocumentPath { get; set; }
        public int StatusId { get; set; }
        public List<BranchExpenseCostTransaction> BranchExpenseCostTransaction { get; set; }
    }

    public class BranchExpenseCostTransaction : BaseEntity
    {
        public int BranchExpenseId { get; set; }
        public int BranchExpenseDetailId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }
        public int WebTransCostCategoryId { get; set; }
        public int CostCategoryId { get; set; }
    }

}
