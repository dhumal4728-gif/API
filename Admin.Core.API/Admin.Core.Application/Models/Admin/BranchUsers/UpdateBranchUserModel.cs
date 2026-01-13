namespace Admin.Core.Application.Models.Admin.BranchUsers
{
    public class UpdateBranchUserModel
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public int BranchInchargeId { get; set; }
        public int ClusterId { get; set; }
        public int GmId { get; set; }
        public int AsmId { get; set; }
        public int RsmId { get; set; }
        public bool IsActive { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }
}
