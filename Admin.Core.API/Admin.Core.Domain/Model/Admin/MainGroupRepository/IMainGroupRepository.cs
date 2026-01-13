using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.MainGroupRepository
{
    public interface IMainGroupRepository
    {
        Task Add(MainGroupAggregate aggregate);
        Task Update(MainGroupAggregate aggregate);
        Task Remove(int id);
        Task<dynamic> Get(int id);
        Task<IEnumerable<dynamic>> GetAll();
    }
}
