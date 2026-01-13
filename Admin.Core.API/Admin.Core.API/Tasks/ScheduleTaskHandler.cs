using Admin.Core.Application.Services;
using Admin.Core.Infrastructure.Constants;
using System;
using System.Threading.Tasks;

namespace Admin.Core.Api.Tasks
{
    public class ScheduleTaskHandler
    {
        //private readonly ScheduleTaskService _scheduleTaskService;

        //public ScheduleTaskHandler(ScheduleTaskService scheduleTaskService)
        //{
        //    _scheduleTaskService = scheduleTaskService;
        //}

        //public async Task SyncFailedTransactionToWebTrans()
        //{
        //    try
        //    {
        //        await _scheduleTaskService.ReSyncWebTransEntries(DocumentType.BranchExpense);
        //        await _scheduleTaskService.ReSyncWebTransEntries(DocumentType.Voucher);
        //        await _scheduleTaskService.ReSyncWebTransEntries(DocumentType.Payment);
        //        await _scheduleTaskService.ReSyncWebTransEntries(DocumentType.BillBooking);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //public async Task SyncWebTransData()
        //{
        //    try
        //    {
        //        await _scheduleTaskService.SyncWebTransData();
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //public async Task GetEmployeeDetailsForIdCardRequest()
        //{
        //    try
        //    {
        //        await _scheduleTaskService.GetEmployeeDetailsForIdCardRequest();
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}
    }
}