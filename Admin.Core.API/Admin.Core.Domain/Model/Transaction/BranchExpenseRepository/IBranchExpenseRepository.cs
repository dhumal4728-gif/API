using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Transaction.BranchExpenseRepository
{
    public interface IBranchExpenseRepository
    {
        Task<int> AddBranchExpense(BranchExpenseAggregate branchExpense);        
        Task UpdateBranchExpenseDetails(BranchExpenseAggregate branchExpenseDetails);
        Task<dynamic> GetPagedBranchExpenseList(string searchText, string sortDirection, string sortProperty, int adminRoleId, string financialYear, int loginBranchId, int currentPage, int perPage);
    }
}
