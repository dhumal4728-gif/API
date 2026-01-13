using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Transaction.BranchCostBudget
{
    public class CreateBranchCostBudgetModel
    {
        public int BranchId { get; set; }
        public int BranchUserMasterId { get; set; }
        public int BranchUserCount { get; set; } 
        public int ChargeHeadId { get; set; }
        public double BudgetAmount { get; set; }
        public string BudgetMonth { get; set; }
        public string BudgetYear { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
}
