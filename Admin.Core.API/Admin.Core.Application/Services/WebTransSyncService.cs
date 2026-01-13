using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Model.Transaction;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Admin.Core.Application.Services
{
    public interface IWebTransSyncService
    {
        Task<CommandResult> SyncWebTransData(ImportType importType, string createdBy);
        Task<CommandResult> GetWebTransSyncedList(string createdBy);
    }

    public class WebTransSyncService// : IWebTransSyncService
    {
    //    private readonly IDbConnectionString _dbConnectionString;
    //    private readonly WebTransService _webtransService;
    //    private readonly IDataImportService _dataImportService;
    //    private readonly ILog _log;
    //    private string _createdBy;

    //    public WebTransSyncService(IDbConnectionString dbConnectionString, WebTransService webtransService, ILog log, IDataImportService dataImportService)
    //    {
    //        _dbConnectionString = dbConnectionString;
    //        _webtransService = webtransService;
    //        //_dataImportService = dataImportService;
    //        _log = log;
    //    }

    //    /// <summary>
    //    /// Function used to sync web trans data by type
    //    /// </summary>
    //    /// <param name="importType"></param>
    //    /// <returns></returns>
    //    public async Task<CommandResult> SyncWebTransData(ImportType importType, string createdBy)
    //    {
    //        try
    //        {
    //            _createdBy = createdBy;
    //            switch (importType)
    //            {
    //                case ImportType.CostCenter:
    //                    await SyncDataFromWebTrans<WebTransCostCenterModel>(importType);
    //                    break;
    //                case ImportType.Ledger:
    //                    //await SyncDataFromWebTrans<WebTransLedgerModel>(importType);
    //                    await SyncDataFromWebTrans<WebTransViewModel>(importType);
    //                    break;
    //                case ImportType.CostCategory:
    //                    await SyncDataFromWebTrans<WebTransCostCategoryModel>(importType);
    //                    break;
    //                case ImportType.MainGroup:
    //                    await SyncDataFromWebTrans<WebTransMainGroupModel>(importType);
    //                    break;
    //                case ImportType.SubGroup:
    //                    await SyncDataFromWebTrans<WebTransSubGroupModel>(importType);
    //                    break;
    //                case ImportType.BranchMaster:
    //                    await SyncDataFromWebTrans<WebTransBranchModel>(importType);
    //                    break;
    //                default:
    //                    break;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            _log.LogException(ex);
    //            return CommandResult.Fail(ex.Message);
    //        }
    //        return CommandResult.Success;
    //    }

    //    /// <summary>
    //    /// private function used to sync web trans data by type
    //    /// </summary>
    //    /// <param name="importType"></param>
    //    /// <returns></returns>
    //    private async Task SyncDataFromWebTrans<T>(ImportType importType)
    //    {
    //        try
    //        {
    //            using (var connection = _dbConnectionString.GetConnection())
    //            {
    //                var result = await _webtransService.GetWebTransListByType<T>(importType);
    //                if (result.IsSuccess)
    //                {
    //                    if (result.Output != null)
    //                    {
    //                        var importDataArray = (WebTransViewModel)result.Output;
    //                        var importTypes = Enum.GetValues(typeof(ImportType));

    //                        if (importType == ImportType.BranchMaster)
    //                        {
    //                            await SyncDataAndPerformCleanUp(ImportType.BranchMaster, ExtensionMethods.ToDataTable(importDataArray.Branches));
    //                        }
    //                        else
    //                        {
    //                            foreach (ImportType type in importTypes)
    //                            {
    //                                switch (type)
    //                                {
    //                                    case ImportType.Ledger:
    //                                        await SyncDataAndPerformCleanUp(ImportType.Ledger, ExtensionMethods.ToDataTable(importDataArray.Ledgers));
    //                                        break;
    //                                    case ImportType.CostCenter:
    //                                        await SyncDataAndPerformCleanUp(ImportType.CostCenter, ExtensionMethods.ToDataTable(importDataArray.CostCenter));
    //                                        break;
    //                                    case ImportType.CostCategory:
    //                                        await SyncDataAndPerformCleanUp(ImportType.CostCategory, ExtensionMethods.ToDataTable(importDataArray.CostCategory));
    //                                        break;
    //                                    case ImportType.MainGroup:
    //                                        await SyncDataAndPerformCleanUp(ImportType.MainGroup, ExtensionMethods.ToDataTable(importDataArray.MainGroup));
    //                                        break;
    //                                    case ImportType.SubGroup:
    //                                        await SyncDataAndPerformCleanUp(ImportType.SubGroup, ExtensionMethods.ToDataTable(importDataArray.SubGroup));
    //                                        break;
    //                                    case ImportType.LedgerToCostCategory:
    //                                        await SyncDataAndPerformCleanUp(ImportType.LedgerToCostCategory, ExtensionMethods.ToDataTable(importDataArray.LedgerToCostCategory));
    //                                        break;
    //                                    case ImportType.CostCategoryToCostCenter:
    //                                        await SyncDataAndPerformCleanUp(ImportType.CostCategoryToCostCenter, ExtensionMethods.ToDataTable(importDataArray.CostCategoryToCostCenter));
    //                                        break;
    //                                }
    //                            }
    //                        }
    //                    }
    //                    //var importDataTable = (DataTable)result.Output;

    //                    ////CLEAR THE RECORDS FOR IMPORT TABLE
    //                    //await connection.ExecuteAsync(SqlConstants.Transaction.SP_SyncWebTransData,
    //                    //    new
    //                    //    {
    //                    //        mode = "clearRecords",
    //                    //        type = Convert.ToString(importType)
    //                    //    }, commandType: CommandType.StoredProcedure);

    //                    ////IMPORT DATA IN IMPORT TABLE
    //                    //await _dataImportService.ImportWebTransData(importDataTable, importType);

    //                    ////PERFORM CLEAN UP AND SYNC ACTIVITY
    //                    //await connection.ExecuteAsync(SqlConstants.Transaction.SP_SyncWebTransData,
    //                    //    new
    //                    //    {
    //                    //        mode = $"Sync{importType.GetEnumDescription()}",
    //                    //        CreatedBy = _createdBy
    //                    //    }, commandType: CommandType.StoredProcedure);
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            _log.LogException(ex);
    //        }
    //    }

    //    /// <summary>
    //    /// Function used to get Synced list based on login user
    //    /// </summary>
    //    /// <param name="createdBy"></param>
    //    /// <returns></returns>
    //    public async Task<CommandResult> GetWebTransSyncedList(string createdBy)
    //    {
    //        try
    //        {
    //            using (var connection = _dbConnectionString.GetConnection())
    //            {
    //                var syncList = await connection.QueryAsync(SqlConstants.Transaction.SP_SyncWebTransData, new { mode = "syncedList", CreatedBy = createdBy }, commandType: CommandType.StoredProcedure);
    //                return CommandResult.SuccessWithOutput(syncList);
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            _log.LogException(ex);
    //            return CommandResult.Fail(ex.Message);
    //        }
    //    }


    //    public async Task SyncDataAndPerformCleanUp(ImportType importType, DataTable importDataTable)
    //    {
    //        using (var connection = _dbConnectionString.GetConnection())
    //        {
    //            //CLEAR THE RECORDS FOR IMPORT TABLE
    //            await connection.ExecuteAsync(SqlConstants.Transaction.SP_SyncWebTransData,
    //            new
    //            {
    //                mode = "clearRecords",
    //                type = Convert.ToString(importType)
    //            }, commandType: CommandType.StoredProcedure);

    //            //IMPORT DATA IN IMPORT TABLE
    //            await _dataImportService.ImportWebTransData(importDataTable, importType);

    //            //PERFORM CLEAN UP AND SYNC ACTIVITY
    //            await connection.ExecuteAsync(SqlConstants.Transaction.SP_SyncWebTransData, new
    //            {
    //                mode = $"Sync{nameof(importType)}",
    //                CreatedBy = _createdBy
    //            }, commandType: CommandType.StoredProcedure);
    //        }
    //    }
    }
}
