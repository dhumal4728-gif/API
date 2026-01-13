namespace Admin.Core.Application.Models.Admin.Category
{
    public class CreateCategoryModel
    {
        public string CategoryName { get; set; }
        public bool IsActive { get; set; }
        public bool IsFranchiseeEligible { get; set; }
    }
}
