using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.AreaRepository
{
    public class AreaAggregate : BaseEntity
    {
        public string AreaName { get; set; }
        public int DistrictId { get; set; }
        public string GmCode { get; set; }
        public string ClusterCode { get; set; }
        public string AsmCode { get; set; }
        public int RegionId { get; set; }
        public bool IsLCL { get; set; }
    }
}
