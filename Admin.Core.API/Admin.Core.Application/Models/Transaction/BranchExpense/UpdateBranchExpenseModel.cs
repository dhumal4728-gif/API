using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.Transaction.BranchExpense
{

    public class UpdateBranchExpenseModel
    {
        //public UpdateBranchExpenseModel()
        //{
        //    BranchExpenseDetails = new List<BranchExpenseDetailsModel>();
        //}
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
        public List<UpdateBranchExpenseDetailsModel> BranchExpenseDetails { get; set; }
    }

    public class UpdateBranchExpenseDetailsModel
    {
        //public BranchExpenseDetailsModel()
        //{
        //    BranchExpenseCostTransaction = new List<BranchExpenseCostTransactionModel>();
        //}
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
        public List<UpdateBranchExpenseCostTransactionModel> BranchExpenseCostTransaction { get; set; }
    }

    public class UpdateBranchExpenseCostTransactionModel
    {
        public int BranchExpenseId { get; set; }
        public int BranchExpenseDetailId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }
        public int WebTransCostCategoryId { get; set; }
        public int CostCategoryId { get; set; }
    }

    public class UpdateBranchExpenseViewModel
    {
        //public BranchExpenseViewModel()
        //{
        //    BranchExpenseCostTransactionPublic = new List<BranchExpenseCostTransactionViewModel>();
        //}
        public int Id { get; set; }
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

        public List<UpdateBranchExpenseCostTransactionViewModel> BranchExpenseCostTransactionPublic { get; set; }
    }
    public class UpdateBranchExpenseCostTransactionViewModel
    {
        public int Id { get; set; }
        public int BranchExpenseId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public string CostCenter { get; set; }
        public double CostAdminApprovalAmount { get; set; }
    }
}

