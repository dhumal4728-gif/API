using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Domain.Model.Admin.BranchStockRepository
{
    public class BranchStockAggregate : BaseEntity
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public long OpeningStock { get; set; }
        public long BranchStock { get; set; }
        public string ModifiedBy { get; set; }
    }
}