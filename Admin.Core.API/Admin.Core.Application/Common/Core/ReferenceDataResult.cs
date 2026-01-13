using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Common.Core
{
    public class ReferenceDataResult
    {
        public int Code { get; set; }
        public string Description { get; set; }
    }

    public class EmployeeSizingInfo
    {
        public int ContactId { get; set; }
        public string FinancialYear { get; set; }
        public string SizingInfo { get; set; }
        public int ItemId { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string RequisitionName { get; set; }
        public string RequisitionDesignation { get; set; }
        public int BranchId { get; set; }
        public string BranchType { get; set; }
        public string PurchaseType { get; set; }
        public string CreatedBy { get; set; }
        public string Department { get; set; }
        public string RequestType { get; set; }
        public float PerUnitPrice { get; set; }
    }
}
