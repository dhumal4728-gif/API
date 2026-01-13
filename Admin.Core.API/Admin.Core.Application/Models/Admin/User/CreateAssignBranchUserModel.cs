namespace Admin.Core.Application.Models.Admin.User
{
    public class CreateAssignBranchUserModel
    {
        public int LoginId { get; set; }
        public int BranchId { get; set; }
        public string BranchCode { get; set; }
        public bool IsActive { get; set; }
    }
}
