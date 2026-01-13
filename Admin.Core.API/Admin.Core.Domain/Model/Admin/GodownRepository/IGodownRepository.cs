using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.GodownRepository
{
    public interface IGodownRepository
    {
        Task Add(GodownAggregate godown);
        Task Update(GodownAggregate godown);
        Task Delete(int id);
        Task<IEnumerable<dynamic>> GetAll();
        Task<IEnumerable<dynamic>> GetPagedGodownList(int displayStart, int displayLength, int sortCol, string sortDir, string search);
        Task<dynamic> Get(int id);
    }
}
