using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Admin.MainGroup
{
    public class UpdateMainGroupModel
    {
        public int Id { get; set; }
        public string MainGroupName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
    }
}
