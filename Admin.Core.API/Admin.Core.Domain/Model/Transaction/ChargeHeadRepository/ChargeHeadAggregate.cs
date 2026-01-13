using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Transaction.ChargeHeadRepository
{
    public class ChargeHeadAggregate : BaseEntity
    {
        public string ChargeHead { get; set; }
        public int SubGroup3Id { get; set; }
        public int LedgerId { get; set; }
        public bool IsForBranch { get; set; }
        public bool IsForHO { get; set; } 
        public string CategoryId { get; set; } 
        public bool IsEntryRestrictedMonthly { get; set; }
       
    }
}
