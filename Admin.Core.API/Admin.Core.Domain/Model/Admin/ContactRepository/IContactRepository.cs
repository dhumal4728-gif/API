using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.ContactRepository
{
    public interface IContactRepository
    {
        Task Add(ContactAggregate contact);
        Task Update(ContactAggregate contact);
        Task Delete(int id);
        Task<dynamic> Get(int id, int candidateId = 0);
        Task<IEnumerable<dynamic>> GetAll(bool includeInActiveRecords = false);
        Task<dynamic> PagingContact(Pagination pagination);
    }
}
