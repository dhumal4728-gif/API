using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.ETrans
{
    public interface IETransDataService
    {
        List<dynamic> GetLedgerList();
        List<dynamic> GetLedgerListForVendor();
        List<dynamic> GetLedgerListForBranch();
        List<dynamic> GetLedgerById(int legerId);
        List<dynamic> GetCostCategoriesByLedgerId(int id);
        List<dynamic> GetEtransLedgersList(bool includeInActive, string searchText);
    }
}
