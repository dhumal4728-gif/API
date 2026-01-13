using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Transaction.CaseIdRepository
{
    public interface ICaseIdRepository
    {

        Task<dynamic> GetPagedCaseIdList(string searchText, string sortDirection, string sortProperty, string financialYear, int currentPage, int perPage, int caseIdType, int statusId);
        Task UpdateCaseIdDetails(CaseIdAggregate caseId);

    }
}
