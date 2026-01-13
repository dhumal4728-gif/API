using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Model.Transaction
{
    public class BranchCostBudgetModel
    {
        public int BranchId { get; set; }
        public int BranchUserMasterId { get; set; }
        public int ChargeHeadId { get; set; }
        public double BudgetAmount { get; set; }
        public string BudgetMonth { get; set; }
        public string BudgetYear { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }
}
