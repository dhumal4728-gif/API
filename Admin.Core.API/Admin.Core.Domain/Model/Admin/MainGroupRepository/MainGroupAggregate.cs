using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.MainGroupRepository
{
    public class MainGroupAggregate : BaseEntity
    {
        public string MainGroupName { get; set; }
        public string Description { get; set; }
    }
}
