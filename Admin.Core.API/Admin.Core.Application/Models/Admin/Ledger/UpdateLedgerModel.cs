namespace Admin.Core.Application.Models.Admin.Ledger
{
    public class UpdateLedgerModel
    {
        public int Id { get; set; }
        public string LedgerName { get; set; }
        public int MainGroupId { get; set; }
        public int SubGroup1Id { get; set; }
        public int SubGroup2Id { get; set; }
        public int SubGroup3Id { get; set; }
        public string EmailId { get; set; }
        public string AcountType { get; set; }
        public int OpeningBalance { get; set; }
        public bool IsActive { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public int CostCategoryId { get; set; }
    }
}
