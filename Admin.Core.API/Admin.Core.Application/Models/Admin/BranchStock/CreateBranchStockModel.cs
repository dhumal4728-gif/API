using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Admin.BranchStock
{
    public class CreateBranchStockModel
    {
        public int BranchId { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public long BranchStock { get; set; }
        public long OpeningStock { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
}
