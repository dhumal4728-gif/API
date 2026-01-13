using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Admin.Item
{
    public class CreateItemModel
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public long ItemStock { get; set; }
        public long OpeningStock { get; set; }
        public double PerUnitPrice { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public bool IsActive { get; set; }
        public bool IsFranchiseeEligible { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public int BranchId { get; set; }
        public int LedgerId { get; set; }
        public string LedgerName { get; set; }
        public bool IsCapitalItem { get; set; }
        public bool IsExpenseItem { get; set; }
        public bool IsUACRequired { get; set; }
    }

    public class DesignationRoleItemModel : CreateItemModel

    {
        public int Id { get; set; }
        public int DesignationId { get; set; }
        public int DesignationRoleId { get; set; }
        public string Location { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public Boolean IsActive { get; set; }
        public string ItemIds { get; set; }
    }
}
