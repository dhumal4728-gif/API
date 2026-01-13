using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Transaction.BranchCostBudgetRepository
{ 
    public interface IBranchCostBudgetRepository
    {
        Task AddBranchCostBudget(BranchCostBudgetAggregate branchCostBudget);
        Task UpdateBranchCostBudget(BranchCostBudgetAggregate model);
        Task<dynamic> Get(int id);

    }
}
