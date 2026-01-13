using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.LedgerRepository
{
    public class LedgerAggregate : BaseEntity
    {
        public string LedgerName { get; set; }
        public string LedgerCode { get; set; }
        public int MainGroupId { get; set; }
        public int SubGroup1Id { get; set; }
        public int SubGroup2Id { get; set; }
        public int SubGroup3Id { get; set; }
        public string EmailId { get; set; }
        public string AcountType { get; set; }
        public int OpeningBalance { get; set; }
        public int CostCategoryId { get; set; }
    }
}
