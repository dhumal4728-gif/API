using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.BranchRepository
{
    public class BranchAggregate : BaseEntity
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }
        public int StateId { get; set; }
        public string StateName { get; set; }
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
        public int CityId { get; set; }
        public string PinCode { get; set; }
        public string CityName { get; set; }
        public string CityGrade { get; set; }
        public int AreaId { get; set; }
        public string AreaName { get; set; }
        public int RegionId { get; set; }
        public string Address { get; set; }
        public long Contact { get; set; }
        public long Mobile { get; set; }
        public string Email { get; set; }
        public string LinkLedger { get; set; }
        public string LCLLedger { get; set; }
        public string CarrierLedger { get; set; }
        public string LedgerName { get; set; }
        public long GcBookingLimit { get; set; }
        public int MonthlyTonnage { get; set; }
        public int NoOfDays { get; set; }
        public int BaseLimit { get; set; }
        public int CostCenterId { get; set; }
        public bool IsHOLogin { get; set; }
        public bool IsLogistics { get; set; }
        public bool IsHub { get; set; }   
        public bool IsDivisionalBranch { get; set; }
        public bool IsRegionalBranch { get; set; }
        public bool IsArea { get; set; }
        public string WeeklyOffDayName { get; set; }
    }
}