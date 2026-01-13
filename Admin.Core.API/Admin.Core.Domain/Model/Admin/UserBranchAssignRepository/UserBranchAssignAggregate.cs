using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.AcessClassRepository
{
    public class UserBranchAssignAggregate : BaseEntity
    {
        public int LoginId { get; set; }
        public int BranchId { get; set; }
        public string BranchCode { get; set; }
    }
}
