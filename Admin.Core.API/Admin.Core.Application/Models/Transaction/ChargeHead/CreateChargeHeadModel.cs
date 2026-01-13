using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.Transaction.ChargeHead
{
    public class CreateChargeHeadModel
    {
        public int Id { get; set; }
        public string ChargeHead { get; set; }
        public string CategoryId { get; set; } 
        public int SubGroup3Id { get; set; }
        public int LedgerId { get; set; }
        public bool IsForBranch { get; set; }
        public bool IsForHO { get; set; }
        public bool IsEntryRestrictedMonthly { get; set; }
        public bool IsActive { get; set; } 
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }
}
