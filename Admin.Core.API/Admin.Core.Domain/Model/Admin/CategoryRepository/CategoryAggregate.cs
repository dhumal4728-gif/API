using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.CategoryRepository
{
   public class CategoryAggregate : BaseEntity
    {
        public string CategoryName{ get; set; }
        public int CategoryId { get; set; }
        public bool IsFranchiseeEligible { get; set;}
    }
}
