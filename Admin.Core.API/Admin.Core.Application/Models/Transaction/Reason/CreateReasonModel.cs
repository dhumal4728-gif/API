using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.Transaction.Reason
{
    public class CreateReasonModel
    {
        // public int Id { get; set; }
        public string Reason { get; set; }
        public int ChargeHeadId { get; set; }
        public bool IsActive { get; set; }
    }
}
