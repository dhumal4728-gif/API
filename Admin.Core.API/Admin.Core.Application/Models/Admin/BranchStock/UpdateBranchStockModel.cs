namespace Admin.Core.Application.Models.Admin.BranchStock
{
    public class UpdateBranchStockModel
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public long BranchStock { get; set; }
        public long OpeningStock { get; set; }
        public string ModifiedBy { get; set; }
    
    }
}
