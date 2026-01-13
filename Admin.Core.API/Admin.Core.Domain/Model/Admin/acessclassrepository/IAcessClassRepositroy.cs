using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Admin.Core.Application.Common.Core;

namespace Admin.Core.Domain.Model.Admin.AcessClassRepository
{
    public interface IAcessClassRepositroy
    {
        void Add(AcessClassAggregate acessClass, string acessType);
        public Task AddMenu(List<AcessClassAggregate> accessClassWiseDetails);
        void Update(AcessClassAggregate acessClass, string acessType);
        void Remove(int id, string acessType);
        AcessClassAggregate Get(int id, string acessType);
        Task<IEnumerable<AcessClassAggregate>> GetAllAsync(string acessType);
        IEnumerable<AcessClassAggregate> GetAccessClassDetails(int id);
        Task<dynamic> GetUserBranchwiseAccessPaging(string searchText, string sortDirection, string sortProperty, int currentPage, int perPage, string accessType);
        Task<IEnumerable<dynamic>> GetActiveSearched(string searchTerm);

    }
}
