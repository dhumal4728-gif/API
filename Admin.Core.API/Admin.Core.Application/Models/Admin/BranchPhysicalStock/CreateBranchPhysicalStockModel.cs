using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Admin.BranchPhysicalStock
{
    public class CreateBranchPhysicalStockModel
    {
        public int BranchId { get; set; }
        public int BranchStock { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int PhysicalStock { get; set; }
        public int Difference { get; set; }
        public int StockMonth { get; set; }
        public string FinancialYear { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }
}
