using System.Collections.Generic;

namespace Admin.Core.Application.Models.Admin.Menu
{
    public class CreateMenuModel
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
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
    public class UserMenuList
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string Icon { get; set; }
        public string CssClass { get; set; }
        public int ParentMenuId { get; set; }
        public bool IsActive { get; set; }
        public int Sequence { get; set; }
        public IEnumerable<UserMenuList> SubMenu { get; set; }
    }
}
