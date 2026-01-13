namespace Admin.Core.Application.Models.Admin.Vendor
{
    public class CreateVendorModel
    {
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
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ContactPerson { get; set; }
        public string Remarks { get; set; }
        public string TermsCondition { get; set; }
        public string Ptec { get; set; }
        public string Msme { get; set; }
        public string FilePath { get; set; }
    }

    public class VendorAttachmentModel
    {
        public int VendorId { get; set; }
        public string VendorFileEncodeUrl { get; set; }
        public string VendorFileName { get; set; }
        public string FileDate { get; set; }
        public decimal Size { get; set; } 
    }
}
