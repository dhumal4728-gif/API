using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.SubGroupRepository
{
    public class SubGroup1Aggregate : BaseEntity
    {
        public int MainGroupId { get; set; }
        public string SubGroupName { get; set; }        
        public string Description { get; set; }
    }

    public class SubGroup2Aggregate : BaseEntity
    {
        public int SubGroup1Id { get; set; }
        public string SubGroupName { get; set; }
        public string Description { get; set; }
    }
}