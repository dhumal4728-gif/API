using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Common
{
    public class MenuDetails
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
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public List<MenuDetails> ChildSubMenu { get; set; }
    }

    public class MenuList
    {
        public string MainMenu { get; set; }
        public string MenuType { get; set; }
        public string MenuUrl { get; set; }
        public List<MenuDetails> SubMenu { get; set; }

    }
}
