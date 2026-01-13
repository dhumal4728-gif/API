using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Domain.Core
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public int TotalCount { get; set; }
        public int TotalRecords { get; set; }
        public bool IsActive { get; set; }
        public string FinancialYear { get; set; }
        public string AdditionalRemarks { get; set; }
        public string ResponsiblePerson { get; set; }
        public string ApprovedBy { get; set; }
        public string Reason { get; set; }
        public int ModifiedBranch { get; set; }
    }
}
