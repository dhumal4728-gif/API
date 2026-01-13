using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.BranchUsersRepository
{
    public class BranchUsersAggregate : BaseEntity
    {
        public int BranchId { get; set; }
        public int BranchInchargeId { get; set; }
        public int ClusterId { get; set; }
        public int GmId { get; set; }
        public int AsmId { get; set; }
        public int RsmId { get; set; }
    }
}
