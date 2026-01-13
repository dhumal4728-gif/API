namespace Admin.Core.Application.Models.Admin.SubCategory
{
    public class UpdateSubCategoryModel
    {
        public int Id { get; set; }
        public string SubCategoryName { get; set; }
        public int CategoryId { get; set; }
        public int Depreciation { get; set; }
        public string DepreciationFrequency { get; set; }
        public bool IsActive { get; set; }
        public bool IsFranchiseeEligible { get; set; }
        public string ModifiedBy { get; set; }
    }
}
