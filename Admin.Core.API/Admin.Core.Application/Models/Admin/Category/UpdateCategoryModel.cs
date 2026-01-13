namespace Admin.Core.Application.Models.Admin.Category
{
    public class UpdateCategoryModel
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public bool IsActive { get; set; }
        public bool IsFranchiseeEligible { get; set; }
    }
}
