using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.PageInsertRepository
{
    public interface IPageInsertRepository
    {
        Task Add(PageInsertAggregate aggregate);
        Task Update(PageInsertAggregate aggregate);
        Task Remove(int id);
        Task<dynamic> Get(int id);
        Task<IEnumerable<dynamic>> GetAll();
    }
   
}
