using System.Collections.Generic;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.SubGroupRepository
{
    public interface ISubGroupRepository
    {
        Task Add<T>(T entity);
        Task Update<T>(T entity);
        Task Remove<T>(int id, T groupType, string modifiedBy);
        Task<dynamic> Get<T>(int id, T groupType);
        Task<IEnumerable<dynamic>> GetAll<T>(T groupType);
    }
}