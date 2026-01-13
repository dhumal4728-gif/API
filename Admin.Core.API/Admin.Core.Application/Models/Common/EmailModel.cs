using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Model.Common
{
    public class EmailModel
    {
        public string Id { get; set; }
        public string OrderNumber { get; set; }
        public int DispatchQuantity { get; set; }
        public string OrderRaisedBy { get; set; }
        public string DocketGcNumber { get; set; }
        public int Year { get; set; }
        public string FromEmailId { get; set; }
        public string ToEmailId { get; set; }
        public string CCEmailId { get; set; }
        public string BCCEmailId { get; set; }
        public string Subject { get; set; }
        public string ApprovedRejectedBy { get; set; }
        public string Reason { get; set; }
        public string EmailBodyContent { get; set; }
        public string EmailAttachmentContent { get; set; }
        public string AdminLiveUrl { get; set; }
        public string OfficialNumber { get; set; }
        public string OfficialEmailId { get; set; }
        public string BranchAddress { get; set; }
        public string WorkLocation { get; set; }
        public string Designation { get; set; }
        public string EmployeeCode { get; set; }
        public string DateOfBirth { get; set; }
        public string BloodGroup { get; set; }
        public int OrderQuantity { get; set; }
        public string FileName { get; set; }
        public string CurrentServerUrl { get; set; }
        public string Location { get; set; }
        public int CandidateId { get; set; }
        public List<OrderRequestModel> Orders { get; set; }
    }
    
    public class OrderRequestModel
    {
        public string ItemName { get; set; }
        public int OrderQuantity { get; set; }
        public int ApprovedQuantity { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
    }
}
