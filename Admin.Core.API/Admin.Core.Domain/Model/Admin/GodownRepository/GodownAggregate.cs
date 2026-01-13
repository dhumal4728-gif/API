using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.GodownRepository
{
    public class GodownAggregate : BaseEntity
    {
        public string GodownType { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int ItemQty { get; set; }
        public int OpeningStock { get; set; }
    }
}
