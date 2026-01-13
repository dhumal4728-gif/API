using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Admin.Branch
{
    public class UpdateBranchModel:BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }
        public int CityId { get; set; }
        public string CityGrade { get; set; }
        public int AreaId { get; set; }
        public int RegionId { get; set; }
        public string PinCode { get; set; }
        public string Address { get; set; }
        public long Contact { get; set; }
        public long Mobile { get; set; }
        public string Email { get; set; }
        public string LinkLedger { get; set; }
        public string LCLLedger { get; set; }
        public string CarrierLedger { get; set; }
        public long GcBookingLimit { get; set; }
        public int CostCenterId { get; set; }
        public bool IsLogistics { get; set; }
        public bool IsHub { get; set; }
        public bool IsDivisionalBranch { get; set; }
        public bool IsRegionalBranch { get; set; }
        public string WeeklyOffDayName { get; set; }
        public bool Isarea { get; set; }
    }
}
