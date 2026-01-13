namespace Admin.Core.Application.Models.Admin.BranchUsers
{
    public class CreateBranchUserModel
    {
        public int BranchId { get; set; }
        public int BranchInchargeId { get; set; }
        public int ClusterId { get; set; }
        public int GmId { get; set; }
        public int AsmId { get; set; }
        public int RsmId { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
}
