namespace Admin.Core.Application.Models.Admin.Item
{
    public class CreateDesignationRoleItemModel
    {
        public int DesignationId { get; set; }
        public int DesignationRoleId { get; set; }
        public string Location { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string ItemIds { get; set; }
        public string CreatedBy { get; set; }
        public bool IsActive { get; set; }
    }
}
