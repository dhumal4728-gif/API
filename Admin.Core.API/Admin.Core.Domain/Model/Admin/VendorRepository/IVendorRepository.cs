using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.VendorRepository
{
    public interface IVendorRepository
    {
        Task<int> Add(VendorAggregate vendor);
        Task AddAttachments(VendorAttachmentAggregate[] vendorAttachments); 
        Task Update(VendorAggregate vendor);
        Task Delete(int id);
        Task<IEnumerable<dynamic>> GetAll();
        Task<IEnumerable<dynamic>> GetPagedVendorList(int displayStart, int displayLength, int sortCol, string sortDir, string search);
        Task<dynamic> Get(int id);
        Task<dynamic> GetVendorWithAttachments(int id);
        Task<dynamic> PagingVendor(Pagination pagination);


    }
}
