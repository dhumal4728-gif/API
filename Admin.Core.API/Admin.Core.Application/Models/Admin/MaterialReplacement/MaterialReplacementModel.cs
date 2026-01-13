using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.Admin.MaterialReplacement
{
    public class MaterialReplacementModel
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public int RequisitionId { get; set; }
        public string RequisitionNumber { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public string ItemPhotoPath { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public int BranchStock { get; set; }
        public int Quantity { get; set; }
        public string Remarks { get; set; }
        public int ApprovalOfficerId { get; set; }
        public int AdminId { get; set; }
        public int StatusId { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string UniqueAssetCode { get; set; }

        //Properties used for replacement admin approval list
        public string DocketGcNumber { get; set; }
        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string ItemName { get; set; }
        public string AssetCode { get; set; }
        public string FinancialYear { get; set; }
    }
}
