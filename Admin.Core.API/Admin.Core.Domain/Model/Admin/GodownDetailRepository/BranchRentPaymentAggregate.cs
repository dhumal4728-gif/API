using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.GodownDetailRepository
{
    public class BranchRentPaymentAggregate
    {
        public int BranchGodownId { get; set; }
        public int BranchId { get; set; }
        public float RentAmount { get; set; }
        public string VoucherNo { get; set; }
        public string VoucherDate { get; set; }
        public int RentMonth { get; set; }
        public string RentFinancialYear { get; set; }
        public int StatusId { get; set; }
        public bool IsActive { get; set; }
        public string Remarks { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }

    public class BranchRentPaymentModel
    {
        public int BranchGodownId { get; set; }
        public int BranchId { get; set; }
        public float RentAmount { get; set; }
        public string VoucherNo { get; set; }
        public string VoucherDate { get; set; }
        public int RentMonth { get; set; }
        public string RentFinancialYear { get; set; }
        public int StatusId { get; set; }
        public bool IsActive { get; set; }
        public string Remarks { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }

}
