using Admin.Core.Application.Common.Core;
using Admin.Core.Infrastructure.Constants;
using System.Data;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Import
{
    public interface IDataImportService
    {
        Task<CommandResult> ImportConsumptionData(string fileName);
        Task<CommandResult> ImportWebTransData(DataTable data, ImportType importType);
        Task<CommandResult> ImportBranchGcData(string fileName);
    }
}
