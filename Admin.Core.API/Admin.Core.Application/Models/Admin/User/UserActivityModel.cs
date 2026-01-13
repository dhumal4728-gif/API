using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Admin.User
{
    public class UserActivityModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string ActivityType { get; set; }
        public string ActivityTime { get; set; }
        public bool IsDataSynchronized { get; set; }
        public string Key { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }

    public class PaymentClosure
    {
        public int Id { get; set; } = 0;
        public string BranchName { get; set; } = null;
        public string Type { get; set; } = null;
        public string OwnerName { get; set; } = null;
        public string Pan { get; set; } = null;
        public string Amount { get; set; } = null;
        public string Remark { get; set; } = null;
        public string AccountNumber { get; set; } = null;
        public string BankName { get; set; } = null;
        public string Ifsc { get; set; } = null;
        public string RentMonth { get; set; } = null;
        public string FinancialYear { get; set; } = null;
        public string IsPaymentDone { get; set; } = null;
        public string TransactionId { get; set; } = null;
        public bool IsActive { get; set; } = true;
    }

}
