using System.Collections.Generic;

namespace Admin.Core.Application.Models.Transaction.CaseId
{
    public class UpdateCaseIdModel
    {
        public int Id { get; set; }
        public string CaseIdNumber { get; set; }
        public int BillBookingId { get; set; }
        public string BillBookingNo { get; set; }
        public int StatusId { get; set; }       
        public string VendorName { get; set; }
        public double Amount { get; set; }
        public string Remark { get; set; }  
        public string ModifiedBy { get; set; }        
        
    }
   
}
