using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.ImportRepository;
using Admin.Core.Infrastructure.Constants;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Import
{
    public class DataImportService : IDataImportService
    {
        private readonly IDataImportRepository _dataImportRepository;
        private readonly ILog _log;

        public DataImportService(IDataImportRepository dataImportRepository, ILog log)
        {
            _dataImportRepository = dataImportRepository;
            _log = log;
        }

        #region "Public Methods"
        
        public async Task<CommandResult> ImportConsumptionData(string fileName)
        {
            try
            {
                var import = new ImportAggregate()
                {
                    BulkImportTableName = "AdminConsumptionDataImportTemp",
                    BulkImportTimeOut = 3600,
                    FileName = fileName,
                    ImportColumns = new Dictionary<string, object>()
                    {
                        { "BranchCode", typeof(int) },
                        { "DocumentCount", typeof(int) },
                        { "ItemCode", typeof(string) },
                        { "ConsumptionDate", typeof(DateTime) }
                    }
                };
                //await _dataImportRepository.ImportData(import);
                await _dataImportRepository.ImportDataV2(import, "consumption");
                return CommandResult.SuccessWithOutput(new { uploadSuccess = true });
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message?.ToString());
            }

        }

        public async Task<CommandResult> ImportWebTransData(DataTable data, ImportType importType)
        {
            try
            {
                var import = new ImportAggregate()
                {
                    BulkImportTableName = GetImportTableName(importType),
                    BulkImportTimeOut = 3600,
                    ImportData = data,
                    ImportColumns = GetImportColumns(importType)
                };
                await _dataImportRepository.ImportWebTransData(import);
                return CommandResult.SuccessWithOutput(new { uploadSuccess = true });
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message?.ToString());
            }
        }

        public async Task<CommandResult> ImportBranchGcData(string fileName)
        {
            try
            {
                var import = new ImportAggregate()
                {
                    BulkImportTableName = "BranchGcCountTemp",
                    BulkImportTimeOut = 3600,
                    FileName = fileName,
                    ImportColumns = new Dictionary<string, object>()
                    {
                        { "BranchId", typeof(int) },
                        { "BranchName", typeof(string) },
                        { "TotalGCCount", typeof(float) },
                        { "TotalWeight", typeof(float) },
                        { "LoaderCount", typeof(float) }
                    }
                };
                //await _dataImportRepository.ImportData(import);
                await _dataImportRepository.ImportDataV2(import, "GC");
                return CommandResult.SuccessWithOutput(new { uploadSuccess = true });
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message?.ToString());
            }

        }

        #endregion

        #region "Private Methods"

        private string GetImportTableName(ImportType importType)
        {
            switch (importType)
            {
                case ImportType.CostCenter:
                    return "WebTransCostCenter";
                case ImportType.Ledger:
                    return "WebTransLedgerMaster";
                case ImportType.CostCategory:
                    return "WebTransCostCategory";
                case ImportType.MainGroup:
                    return "WebTransMainGroup";
                case ImportType.SubGroup:
                    return "WebTransSubGroup";
                case ImportType.BranchMaster:
                    return "WebTransBranchMaster";
                case ImportType.LedgerToCostCategory:
                    return "WebTransLedgerToCostCategory";
                case ImportType.CostCategoryToCostCenter:
                    return "WebTransCostCategoryToCostCenter";
                default:
                    return string.Empty;
            }
        }

        private Dictionary<string, object> GetImportColumns(ImportType importType)
        {
            switch (importType)
            {
                case ImportType.CostCenter:
                    return new Dictionary<string, object>() { { "CostCenter", typeof(string) }, { "CostCenterId", typeof(long) }, { "CostCategoryId", typeof(long) } };
                case ImportType.Ledger:
                    return new Dictionary<string, object>() { { "LedgerId", typeof(long) }, { "LedgerName", typeof(string) }, { "CostCategoryId", typeof(long) }, { "MainGroupId", typeof(long) },
                        { "MainGroupName", typeof(string) }, { "SubGroupId", typeof(long) }, {"SubGroupName", typeof(string) }, {"BillWise", typeof(bool) }, { "IsCostCenterApplicable", typeof(bool) },
                        {"Status", typeof(string) } };
                case ImportType.CostCategory:
                    return new Dictionary<string, object>() { { "CostCategoryId", typeof(long) }, { "CostCategoryName", typeof(string) } };
                case ImportType.MainGroup:
                    return new Dictionary<string, object>() { { "MainGroupId", typeof(long) }, { "GroupName", typeof(string) }, { "Nature", typeof(string) }, { "Posted", typeof(long) }, { "MainGroupUniqueId", typeof(long) },
                        { "BusinessAccUniqueId", typeof(long) }, { "IsEdit", typeof(long) }, { "GroupReference", typeof(string) }};
                case ImportType.SubGroup:
                    return new Dictionary<string, object>() { { "SubGroupId", typeof(long) }, { "SubGroupName", typeof(string) }, { "Nature", typeof(string) }, { "Posted", typeof(long) }, { "MainGroupUniqueId", typeof(long) },
                        { "BusinessAccUniqueId", typeof(long) }, { "IsEdit", typeof(long) }, { "GroupReference", typeof(string) }};
                case ImportType.BranchMaster:
                    return new Dictionary<string, object>() { { "BranchId", typeof(long) }, { "BranchCode", typeof(string) }, { "BranchName", typeof(string) }, { "BranchAddress", typeof(string) },
                        { "BranchEmail", typeof(string) }, { "LedgerId", typeof(long) }, { "ControllingArea", typeof(string) }, { "BranchType", typeof(string) }, { "Type", typeof(string) }, { "Status", typeof(string) } };
                case ImportType.LedgerToCostCategory:
                    return new Dictionary<string, object>() { { "LedgerId", typeof(long) }, { "CostCategoryId", typeof(long) } };
                case ImportType.CostCategoryToCostCenter:
                    return new Dictionary<string, object>() { { "CostCategoryId", typeof(long) }, { "CostCenterId", typeof(long) } };
                default:
                    return new Dictionary<string, object>();
            }
        }

        #endregion
    }
}
