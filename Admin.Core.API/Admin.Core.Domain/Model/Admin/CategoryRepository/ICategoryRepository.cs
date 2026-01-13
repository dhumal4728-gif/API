using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.CategoryRepository
{
 public interface ICategorySubCategoryRepository
    {
        Task Add<T>(T entity);
        Task Update<T>(T entity);
        Task Remove<T>(int id, T entity, string modifiedBy);
        Task<T> Get<T>(int id, T entity, CancellationToken cancellationToken);
        Task<IEnumerable<T>> GetAll<T>(T entity, CancellationToken cancellationToken);
    }
}
