using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Admin.Vendor
{
    public class UpdateVendorModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int VendorTypeId { get; set; }
        public string Address { get; set; }
        public string Contact { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string VendorGstNo { get; set; }
        public int CreditPeriod { get; set; }
        public string VendorBankName { get; set; }
        public long VendorAccountNumber { get; set; }
        public string BankIfscCode { get; set; }
        public string Pan { get; set; }

        public string AadharCardNo { get; set; }
        public bool IsTDSRequired { get; set; }
        public int LinkLedger { get; set; }
        public bool IsActive { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string ContactPerson { get; set; }
        public string Remarks { get; set; }
        public string TermsCondition { get; set; }
        public string Ptec { get; set; }
        public string Msme { get; set; }
        public string FilePath { get; set; }
    }
}
