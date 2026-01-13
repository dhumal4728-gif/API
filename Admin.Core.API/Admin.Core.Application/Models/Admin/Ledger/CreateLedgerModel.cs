namespace Admin.Core.Application.Models.Admin.Ledger
{
    public class CreateLedgerModel
    {
        public string LedgerName { get; set; }
        public int MainGroupId { get; set; }
        public int SubGroup1Id { get; set; }
        public int SubGroup2Id { get; set; }
        public int SubGroup3Id { get; set; }
        public string EmailId { get; set; }
        public string AcountType { get; set; }
        public int OpeningBalance { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public int CostCategoryId { get; set; }
    }
}
