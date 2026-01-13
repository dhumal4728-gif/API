using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Model.Admin
{
    public class AcessClassModel
    {
        public int Id { get; set; }
        public string AcessClassName { get; set; }
        public string Description { get; set; }

        /// <summary>
        /// This Class Define Userwise Acess Class Entity
        /// </summary>
        /// 

        public int LogintId { get; set; }
        public int AcessClassId { get; set; }
        public string FullName { get; set; }


        /// <summary>
        /// This Class Define User Login Branch Acess Class Entity
        /// </summary>
        /// 
      
        public int BranchId { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }

        /// <summary>
        /// This Class Define AccessClasswiseDetails
        /// </summary>
        /// 

        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public bool IsActive { get; set; }

        /// <summary>
        /// This lDefine Base Entity
        /// </summary>
        /// 
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }

        public bool IsForAdmin { get; set; }
        public bool IsForHR { get; set; }
        public bool IsForDvr { get; set; }
        public bool IsForContainer { get; set; }
        public bool IsForTruck { get; set; }
    }

}
