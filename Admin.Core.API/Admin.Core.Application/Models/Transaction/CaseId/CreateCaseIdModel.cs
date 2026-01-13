using System.Collections.Generic;

namespace Admin.Core.Application.Models.Transaction.CaseId
{
    public class CreateCaseIdModel
    {
        public long WebTransVoucherId { get; set; }
        public string ModeOfDocument { get; set; }//
        public string MRNNumber { get; set; }
        public string DocumentNo { get; set; }
        public string SelectedInvoices { get; set; }
        public string DocumentDate { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public string Remark { get; set; }
        public double TotalGSTAmt { get; set; }
        public double Discount { get; set; }
        public double GrandTotal { get; set; }
        public int CostCenterId { get; set; }
        public int StatusId { get; set; }
        public string FinancialYear { get; set; }
        public int LoginBranchId { get; set; }
        public int TotalCount { get; set; }
        public int TotalRecords { get; set; }
        public string CreatedBy { get; set; }
        public string MRNUser { get; set; }
        public string UserName { get; set; }
        public string CreatedOn { get; set; }//count = 19 + 1list        
    }

    
}
