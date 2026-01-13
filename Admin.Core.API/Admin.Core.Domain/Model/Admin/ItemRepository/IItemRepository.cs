using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.ItemRepository
{
    public interface IItemRepository
    {
        #region Item Master CRUD Functions
        Task Add(ItemAggregate items);
        Task Update(ItemAggregate items);
        Task Remove(int id);
        Task<dynamic> Get(int id);
        Task<IEnumerable<dynamic>> GetPagedItemList(int displayStart, int displayLength, int sortCol, string sortDir, string search);
        Task<IEnumerable<dynamic>> GetAll();

        //Task AddDesigItem(DesignationRoleItemAggregate items);
        //Task UpdateDesigItem(DesignationRoleItemAggregate items);
        #endregion Item Master CRUD Functions


        #region Designation Item mapping Functions
        Task AddDesignationItemMapping(DesignationRoleItemAggregate model);
        Task UpdateDesignationItemMapping(DesignationRoleItemAggregate model);


        Task<dynamic> GetDesignationItem(int id);
        Task<IEnumerable<dynamic>> GetAllDesignationItemList();
        #endregion Designation Item mapping Functions
        Task<dynamic> PagingItem(Pagination pagination);


    }
}
