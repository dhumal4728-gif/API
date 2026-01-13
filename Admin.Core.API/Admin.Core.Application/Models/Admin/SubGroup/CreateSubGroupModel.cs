namespace Admin.Core.Application.Models.Admin.SubGroup
{
    public class CreateSubGroup1Model
    {
        public int MainGroupId { get; set; }
        public string SubGroupName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
    }

    public class CreateSubGroup2Model
    {
        public int SubGroup1Id { get; set; }
        public string SubGroupName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
    }
}
