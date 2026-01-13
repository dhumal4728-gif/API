namespace Admin.Core.Application.Models.Admin.Area
{
    public class UpdateAreaModel
    {
        public int Id { get; set; }
        public string AreaName { get; set; }
        public int DistrictId { get; set; }
        public string GmCode { get; set; }
        public string ClusterCode { get; set; }
        public string AsmCode { get; set; }
        public int RegionId { get; set; }
        public bool IsLCL { get; set; }
    }
}
