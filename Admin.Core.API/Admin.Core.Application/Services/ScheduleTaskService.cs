using Admin.Core.Application.Model.Common;
using Admin.Core.Application.Model.Transaction;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Application.Services
{
    public class ScheduleTaskService
    {
        //    private readonly IDbConnectionString _dbConnectionString;
        //    private readonly IAccountEffectService _accountEffectService;
        //    private readonly WebTransSyncService _webTransSyncService;
        //    private readonly IRequisitionService _requisitionService;
        //    private readonly INotificationService _notificationService;

        //    public ScheduleTaskService(IDbConnectionString dbConnectionString, IAccountEffectService accountEffectService, WebTransSyncService webTransSyncService,
        //        IRequisitionService requisitionService, INotificationService notificationService)
        //    {
        //        _dbConnectionString = dbConnectionString;
        //        _accountEffectService = accountEffectService;
        //        _webTransSyncService = webTransSyncService;
        //        _requisitionService = requisitionService;
        //        _notificationService = notificationService;
        //    }


        //    public async Task SyncWebTransData()
        //    {
        //        try
        //        {
        //            await _webTransSyncService.SyncWebTransData(ImportType.Ledger, "Hangfire Job");
        //            //await _webTransSyncService.SyncWebTransData(ImportType.BranchMaster, "Hangfire Job");
        //        }
        //        catch (Exception)
        //        {
        //            throw;
        //        }
        //    }

        //    public async Task ReSyncWebTransEntries(DocumentType documentType)
        //    {
        //        try
        //        {
        //            await SyncFailedTransactionToWebTrans(documentType);
        //        }
        //        catch (Exception ex)
        //        {
        //            throw;
        //        }
        //    }

        //    public async Task SyncFailedTransactionToWebTrans(DocumentType documentType)
        //    {
        //        try
        //        {
        //            using (var connection = _dbConnectionString.GetConnection())
        //            {
        //                var transactionIdList = await connection.QueryAsync<BranchExpenseModel>(SqlConstants.Transaction.SP_SyncWebTransData, new { mode = "syncFailedTransaction", type = Convert.ToString(documentType) }, commandType: CommandType.StoredProcedure);

        //                if (transactionIdList != null && transactionIdList.Count() > 0)
        //                {
        //                    foreach (var transactionEntry in transactionIdList)
        //                    {
        //                        await _accountEffectService.PushDataToWebtransAndAccountEffect(transactionEntry.Id, SqlMode.Insert, documentType, "Hangfire Job");
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw;
        //        }
        //    }

        //    public async Task GetEmployeeDetailsForIdCardRequest()
        //    {
        //        try
        //        {
        //            //var requisitionModel = new List<RequisitionModel>();
        //            //using (var connection = _dbConnectionString.GetConnection())
        //            //{
        //            //    var requisitionList = await connection.QueryMultipleAsync(SqlConstants.Requisition.SP_GetEmployeeDetailsForIdCardRequest, 
        //            //        null, commandType: CommandType.StoredProcedure);

        //            //    requisitionModel = requisitionList.Read<RequisitionModel>().ToList();
        //            //    if (requisitionModel.Count > 0)
        //            //    {
        //            //        var requisitionItem = requisitionList.Read<RequisitionItemModel>().ToList();
        //            //        requisitionModel.ForEach(async requisition =>
        //            //        {
        //            //            requisition.RequisitionItems = requisitionItem;
        //            //            requisition.RequisitionItems.ForEach(item =>
        //            //            {
        //            //                item.CreatedBy = requisition.CreatedBy;
        //            //                item.BranchId = requisition.BranchId;
        //            //                item.UserId = requisition.UserId;
        //            //            });

        //            //            var requisitionNo = await _requisitionService.AddRequisition(requisition);
        //            //            if (requisitionNo.IsSuccess)
        //            //            {
        //            //                await _notificationService.SendNotification(EventType.EmployeeIdCard, new EmailModel
        //            //                {
        //            //                    Id = requisition.UserId.ToString(),
        //            //                    OrderNumber = Convert.ToString(((Tuple<int, string>)requisitionNo.Output).Item1),
        //            //                    CurrentServerUrl = ConfigurationManager.AppSettings["currentUrl"],
        //            //                    CandidateId = requisition.CandidateId,
        //            //                    FileName = requisition.ImagePath,
        //            //                    Location = requisition.Location
        //            //                });
        //            //            }
        //            //        });
        //            //    }
        //            //}
        //        }
        //        catch (Exception ex)
        //        {
        //            throw;
        //        }
        //    }
    }
}
