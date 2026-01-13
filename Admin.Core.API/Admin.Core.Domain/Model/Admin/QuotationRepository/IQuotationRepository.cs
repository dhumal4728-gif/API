using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.QuotationRepository
{
    public interface IQuotationRepository
    {
        Task<int> AddQuotation(QuotationAggregate quotation);
        Task UpdateQuotation(QuotationAggregate quotation);
        Task RemoveQuotation(int id);
        Task<dynamic> GetQuotation(int id);
        Task<IEnumerable<dynamic>> GetAllQuotation(string financialYear);
        Task<dynamic> PagingQuotation(Pagination pagination);

    }
}
