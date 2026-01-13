using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Transaction.CostCategoryRepository
{
    public interface ICostCategoryRepository
    {
        Task AddCostCategory(CostCategoryAggregate costCategory);
    }
}
