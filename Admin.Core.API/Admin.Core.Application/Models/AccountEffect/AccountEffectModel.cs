using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.AccountEffect
{
    public class AccountEffectModel
    {
        public int Id { get; set; }
        public string DocumentName { get; set; }
        public int DocumentId { get; set; }
        public string DocumentNo { get; set; }
        public string DocumentDate { get; set; }
        public string SubDocumentNo { get; set; }
        public int BranchId { get; set; }
        public string VoucherType { get; set; }
        public string PaymentMode { get; set; }
        public int LedgerId { get; set; }
        public string LedgerCode { get; set; }
        public int MainGroupId { get; set; }
        public int Subgroup1Id { get; set; }
        public int Subgroup2Id { get; set; }
        public int Subgroup3Id { get; set; }
        public string PartyCode { get; set; }
        public string AccountType { get; set; }
        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
        public double BalanceAmt { get; set; }
        public string Remark { get; set; }
        public string Narration { get; set; }
        public string ChequeNo { get; set; }
        public string ChequeDate { get; set; }
        public double ChequeAmount { get; set; }
        public string Reason { get; set; }
        public string MultipleCostCenterApply { get; set; }
        public string InFavour { get; set; }
        public string FinYear { get; set; }
        public string WebTransVoucherId { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }

        //PROPERTIES USED FOR BINDING REPORT
        public int BranchExpenseId { get; set; }
        public string BranchName { get; set; }
        public string Particular { get; set; }
        public string MainGroupName { get; set; }
        public string SubGroup1 { get; set; }
        public string SubGroup2 { get; set; }
        public string SubGroup3 { get; set; }
        public double Amount { get; set; }
        public List<AccountEffectCostTransaction> CostTransactions { get; set; }
    }

    public class AccountEffectCostTransaction
    {
        public int BranchExpenseId { get; set; }
        public int BranchExpenseDetailId { get; set; }
        public int CostCenterId { get; set; }
        public string AccountType { get; set; }
        public double Amount { get; set; }

        //PROPERTIES USED FOR BINDING REPORT
        public string DocumentNo { get; set; }
        public string CostCenter { get; set; }
        public double AdminApprovalAmount { get; set; }
    }
}

