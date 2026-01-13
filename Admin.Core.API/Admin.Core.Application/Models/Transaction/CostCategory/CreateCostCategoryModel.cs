using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.Transaction.CostCategory
{
    public class CreateCostCategoryModel
    {
        public string CostCategoryName { get; set; }
        public int ContactId { get; set; }
        public bool IsEmployeeWise { get; set; }
        public bool IsBranchWise { get; set; }
        public bool IsVehicleWise { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
}
