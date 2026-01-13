namespace Admin.Core.Application.Models.Admin.Item
{
    public class UpdateDesignationRoleItemModel
    {
        public int Id { get; set; }
        public int DesignationId { get; set; }
        public int DesignationRoleId { get; set; }
        public string Location { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string ItemIds { get; set; }
        public string ModifiedBy { get; set; }
        public bool IsActive { get; set; }
    }
}
