using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Model.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.AcessClass
{
    public interface IAcessClassService
    {
        CommandResult Add(AcessClassModel acessClass, string acessType);
        CommandResult Update(AcessClassModel acessClass, string acessType);
        CommandResult Remove(int id, string acessType);
        CommandResult Get(int id, string acessType);
        CommandResult GetAll(string acessType);
        CommandResult GetBranchAccessByUser(int userId);
        Task<dynamic> GetUserAccessByBranch(int branchId);
        CommandResult AddAccessClassMenuDetails(List<AcessClassModel> accessClassWiseDetails);
        CommandResult GetAccessClassDetails(int id);
       // Task<IEnumerable<dynamic>> GetUserBranchwiseAccessPaging(string searchText, string sortDirection, string sortProperty, int currentPage, int perPage);
    }
}
