using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.SubCategoryRepository
{
    public class SubCategoryAggregate : BaseEntity
    {
        public int CategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public int SubCategoryId { get; set; }
        public int Depreciation { get; set; }
        public string DepreciationFrequency { get; set; }
        public bool IsFranchiseeEligible { get; set; }
    }
}
