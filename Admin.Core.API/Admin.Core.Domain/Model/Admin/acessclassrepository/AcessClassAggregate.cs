using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.AcessClassRepository
{
    /// <summary>
    /// This Class Define Acess Class Entity
    /// </summary>
    public class AcessClassAggregate : BaseEntity
    {

        public string AcessClassName { get; set; }
        public string Description { get; set; }
        public string FullName { get; set; }

        /// <summary>
        /// This property Define Userwise Acess Class Entity
        /// </summary>
        /// 
        public int LogintId { get; set; }
        public int AcessClassId { get; set; }

        /// <summary>
        /// This property Define User Login Branch Acess Class Entity
        /// </summary>
        /// 

        public int BranchId { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public bool IsActive { get; set; }

    

        /// <summary>
        /// This property Define AccessClasswiseDetails
        /// </summary>
        ///  

        public int MenuId { get; set; }
        public string MenuName { get; set; }

        public bool IsForAdmin { get; set; }
        public bool IsForHR { get; set; }
        public bool IsForDvr { get; set; }
        public bool IsForContainer { get; set; }
        public bool IsForTruck { get; set; }

    }
}
