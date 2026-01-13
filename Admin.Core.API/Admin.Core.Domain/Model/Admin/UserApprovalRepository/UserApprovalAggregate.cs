using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.UserApprovalRepository
{
    public class UserApprovalAggregate : BaseEntity
    {
        public int CategoryId { get; set; }
        public int BranchId { get; set; }
        public int ApprovalOfficerId { get; set; }
        public int AdminApprovalId { get; set; }
    }
}
