using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Transaction.BranchCostBudgetRepository
{
    public class BranchCostBudgetAggregate : BaseEntity
    {
        public int BranchId { get; set; }
        public int BranchUserMasterId { get; set; }
        public int ChargeHeadId { get; set; }
        public double BudgetAmount { get; set; }
        public string BudgetMonth { get; set; }
        public string BudgetYear { get; set; }
    }
}
