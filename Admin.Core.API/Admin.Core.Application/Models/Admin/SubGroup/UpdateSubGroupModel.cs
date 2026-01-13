namespace Admin.Core.Application.Models.Admin.SubGroup
{
    public class UpdateSubGroup1Model
    {
        public int Id { get; set; }
        public int MainGroupId { get; set; }
        public string SubGroupName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }

    public class UpdateSubGroup2Model
    {
        public int Id { get; set; }
        public int SubGroup1Id { get; set; }
        public string SubGroupName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }
}
