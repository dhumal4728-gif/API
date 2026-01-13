using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.Transaction.BranchExpense
{

    public class CreateBranchExpenseModel
    {
        //public bool IsActive { get; set; }
        public string DocumentNo { get; set; }
        public string DocumentDate { get; set; }
        public string ExpenseMode { get; set; }
        public int VoucherType { get; set; }
        public string InvoiceNo { get; set; }
        public int VendorId { get; set; }
        public int BranchId { get; set; }
        public string Remarks { get; set; }
        public string FinancialYear { get; set; }
        public int AdminApprovalId { get; set; }
        public string AdminApprovalDate { get; set; }
        public int StatusId { get; set; }
        public int LoginBranchId { get; set; }
        //public int TotalCount { get; set; }
        //public int TotalRecords { get; set; }
        //public string CreatedBy { get; set; }
        //public string CreatedOn { get; set; }
        //public string AccessKey { get; set; }
        public long WebTransVoucherId { get; set; }
        //public string AdminApprovalEmpCode { get; set; }
        //public int BranchExpenseDetailsId { get; set; }
        public List<BranchExpenseDetailsModel> BranchExpenseDetails { get; set; }
    }

    public class BranchExpenseDetailsModel
    {
        public int Id { get; set; }
        public int BranchExpenseId { get; set; }
        public string BillDate { get; set; }
        public string DocumentNo { get; set; }
        public string RequesitionNo { get; set; }
        //public string RequesitionId { get; set; }
        public int ChargeheadId { get; set; }
        public double Amount { get; set; }
        public int AdminApprovalId { get; set; }
        public string AdminApprovalName { get; set; }
        public string AdminApprovalDate { get; set; }
        //public double AdminApprovalAmount { get; set; }
        public string ExpenseDocumentPath { get; set; }
        //public string ChargeHeadTotalMonthAmt { get; set; }
        public int StatusId { get; set; }
        public string Remark { get; set; }
        //public string CreatedBy { get; set; }
        //public string CreatedOn { get; set; }
        //public string ModifiedBy { get; set; }
        //public string ModifiedOn { get; set; }
        //public string ChargeHead { get; set; }
        //public string TransactionStatus { get; set; }
        public List<BranchExpenseCostTransactionModel> BranchExpenseCostTransaction { get; set; }
    }

    public class BranchExpenseCostTransactionModel
    {
        public int BranchExpenseId { get; set; }
        public int BranchExpenseDetailId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }
        public int WebTransCostCategoryId { get; set; }
        public int CostCategoryId { get; set; }
    }

    //Below class is used in BillPaymentService > GetBranchBillBookingList function
    public class BranchExpenseViewModel
    {
        //public BranchExpenseViewModel()
        //{
        //    BranchExpenseCostTransactionPublic = new List<BranchExpenseCostTransactionViewModel>();
        //}
        public string DocumentNo { get; set; }
        public string DocumentDate { get; set; }
        public string InvoiceNo { get; set; }
        public string BranchName { get; set; }
        public int BranchId { get; set; }
        public int ChargeheadId { get; set; }
        public string ChargeHead { get; set; }
        public int BranchExpenseId { get; set; }
        public double Amount { get; set; }
        public int AdminApprovalId { get; set; }
        public string AdminApprovalName { get; set; }
        public string AdminApprovalDate { get; set; }
        public double AdminApprovalAmount { get; set; }
        public string ExpenseDocumentPath { get; set; }

        public List<BranchExpenseCostTransactionViewModel> BranchExpenseCostTransactionPublic { get; set; }
    }
    public class BranchExpenseCostTransactionViewModel
    {
        public int Id { get; set; }
        public int BranchExpenseId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public string CostCenter { get; set; }
        public double CostAdminApprovalAmount { get; set; }
    }
}

