namespace Admin.Core.Application.Models.Admin.Menu
{
    public class UpdateMenuModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ParentId { get; set; }
        public int MainParentId { get; set; }
        public int Sequence { get; set; }
        public string URL { get; set; }
        public string LoginFlag { get; set; }
        public string LinkFlag { get; set; }
        public int MainMenuId { get; set; }
        public int MenuFlag { get; set; }
        public bool IsActive { get; set; }
        public bool IsForAdmin { get; set; }
        public bool IsForHR { get; set; }
        public bool IsForDvr { get; set; }
        public bool IsForContainer { get; set; }
        public bool IsForTruck { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }
}
