using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Models.Admin.MainGroup
{
    public class CreateMainGroupModel
    {
        public string MainGroupName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
}
