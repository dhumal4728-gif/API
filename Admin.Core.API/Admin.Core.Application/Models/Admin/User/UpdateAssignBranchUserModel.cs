using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Admin.User
{
    public class UpdateAssignBranchUserModel
    {
        public int Id { get; set; }
        public int LoginId { get; set; }
        public int BranchId { get; set; }
        public string BranchCode { get; set; }
        public bool IsActive { get; set; }
    }
}
