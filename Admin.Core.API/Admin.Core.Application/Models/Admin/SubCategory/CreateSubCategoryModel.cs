using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Admin.SubCategory
{
    public class CreateSubCategoryModel
    {
        public int CategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public int Depreciation { get; set; }
        public string DepreciationFrequency { get; set; }
        public bool IsActive { get; set; }
        public bool IsFranchiseeEligible { get; set; }
        public string CreatedBy { get; set; }
    }
}
