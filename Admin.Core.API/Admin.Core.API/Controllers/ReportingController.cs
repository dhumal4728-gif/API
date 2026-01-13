using Admin.Core.Application.Features.Admin.Reporting.Queries;
 using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers
{
    [Route("api/reports")]
    [ApiController]
    public class ReportingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReportingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("consumption")]
        public async Task<IActionResult> GetConsumptionReport(int month, int itemId, int year)
        {
            var result = await _mediator.Send(new GetConsumptionReportQuery { Month = month, ItemId = itemId, Year = year });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //[HttpPost]
        //[Route("updateConsumptionData")]
        //public async Task<IActionResult> UpdateBranchStockConsumption(int month, int year)
        //{
        //    var result = await _mediator.Send(new UpdateBranchStockConsumptionQuery (month, year);
        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest(result.FailureReason);
        //    }
        //    return Ok(result.Output);
        //}

        [HttpGet]
        [Route("materialReceivedPendingList")]
        public async Task<IActionResult> GetMaterialReceivedPendingList(string financialYear)
        {
            var result = await _mediator.Send(new GetMaterialReceivedPendingListQuery { FinancialYear = financialYear });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("requisitionApprovalPendingList")]
        public async Task<IActionResult> GetRequisitionApprovalPendingList()
        {
            var requisitionResult = await _mediator.Send(new GetRequisitionApprovalPendingListQuery());
            if (!requisitionResult.IsSuccess)
            {
                return BadRequest(requisitionResult.FailureReason);
            }
            return Ok(requisitionResult.Output);
        }


        [HttpGet]
        [Route("hoStockInwardOutwardReport")]
        public async Task<IActionResult> GetHOStockInwardOutwardReport(string fromDate, string toDate, string financialYear, string searchText)
        {
            var inwardOutwardResult = await _mediator.Send(new GetHOStockInwardOutwardReportQuery
            {
                FromDate = fromDate,
                ToDate = toDate,
                FinancialYear = financialYear,
                SearchText = searchText
            });

            if (!inwardOutwardResult.IsSuccess)
            {
                return BadRequest(inwardOutwardResult.FailureReason);
            }
            return Ok(inwardOutwardResult.Output);
        }

        [HttpGet]
        [Route("getItemWisePOReport")]
        public async Task<IActionResult> GetItemWisePOReport(string fromDate, string toDate, string searchText)
        {
            var itemwisePOList = await _mediator.Send(new GetItemWisePOReportQuery { FromDate = fromDate, ToDate = toDate, SearchText = searchText });
            if (!itemwisePOList.IsSuccess)
            {
                return BadRequest(itemwisePOList.FailureReason);
            }
            return Ok(itemwisePOList.Output);
        }

        [HttpGet]
        [Route("branchInwardOutwardReport")]
        public async Task<IActionResult> GetBranchInwardOutwardReport(string fromDate, string toDate, string searchText)
        {
            var branchInwardOutwardResult = await _mediator.Send(new GetBranchInwardOutwardReportQuery { FromDate = fromDate, ToDate = toDate, SearchText = searchText });
            if (!branchInwardOutwardResult.IsSuccess)
            {
                return BadRequest(branchInwardOutwardResult.FailureReason);
            }
            return Ok(branchInwardOutwardResult.Output);
        }

        [HttpGet]
        [Route("individualAssetAllocationReport")]
        public async Task<IActionResult> GetIndividualAssetAllocationReport(string itemId, string fromDate, string toDate, string financialYear, int statusId, string searchText)
        {
            var assetAllocationResult = await _mediator.Send(new GetIndividualAssetAllocationReportQuery
            {
                ItemId = itemId,
                FromDate = fromDate,
                ToDate = toDate,
                FinancialYear = financialYear,
                StatusId = statusId,
                SearchText = searchText
            });
            if (!assetAllocationResult.IsSuccess)
            {
                return BadRequest(assetAllocationResult.FailureReason);
            }
            return Ok(assetAllocationResult.Output);
        }

        [HttpGet]
        [Route("requisitionStatusList")]
        public async Task<IActionResult> GetRequisitionStatusList(int adminId, string fromDate, string toDate, bool isExcelExportRequired, string searchText, int isForStore)
        {
            var result = await _mediator.Send(new GetRequisitionStatusListQuery { AdminId = adminId, FromDate = fromDate, ToDate = toDate, SearchText = searchText, isForStore = isForStore });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            //if (isExcelExportRequired)
            //{
            //    _reportingService.GenerateRequisitionStatusReportExcel(requisitionStatusReportResult);
            //}
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("GetRequisitionStatusListForExcel")]
        public async Task<IActionResult> GetRequisitionStatusListForExcel(int adminId, string fromDate, string toDate, bool isExcelExportRequired, int isForStore)
        {
            var result = await _mediator.Send(new GetRequisitionStatusReportDataForExcelQuery { AdminId = adminId, FromDate = fromDate, ToDate = toDate, isForStore = isForStore });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            //if (isExcelExportRequired)
            //{
            //    _reportingService.GenerateRequisitionStatusReportExcel(requisitionStatusReportResult);
            //}
            return Ok(result.Output);
        }

        //[HttpGet]
        //[Route("activityList")]
        //public async Task<IActionResult> GetActivityList(string fromDate, string toDate)
        //{
        //    var activityReportResult = await _mediator.Send(new GetActivityReportQuery(fromDate, toDate);
        //    if (!activityReportResult.IsSuccess)
        //    {
        //        return BadRequest(activityReportResult.FailureReason);
        //    }
        //    return Ok(activityReportResult.Output);
        //}

        [HttpGet]
        [Route("getBranchExpenseReport")]
        public async Task<IActionResult> GetBranchExpensAllDataReport(string fromDate, string toDate, int branchId, int roleId)
        {
            var result = await _mediator.Send(new GetBranchExpensAllDataReportQuery
            {
                FromDate = fromDate,
                ToDate = toDate,
                BranchId = branchId,
                RoleId = roleId
            });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getLedgerReport")]
        public async Task<IActionResult> GetLedgerReport(string fromDate, string toDate, int ledgerId)
        {
            var ledgerReportResult = await _mediator.Send(new GetLedgerReportQuery { FromDate = fromDate, ToDate = toDate, LedgerId = ledgerId });
            if (!ledgerReportResult.IsSuccess)
            {
                return BadRequest(ledgerReportResult.FailureReason);
            }
            return Ok(ledgerReportResult.Output);
        }

        //[HttpGet]
        //[Route("getExcelData")]
        //public async Task<IActionResult> GenerateExcel(string fromDate, string toDate, int branchId, int role)
        //{
        //    var result = await _mediator.Send(new GetBranchExpensAllDataReport(fromDate, toDate, branchId, role);
        //    _reportingService.GenerateExcel((List<AccountEffectModel>)result.Output);
        //    return Ok();
        //}

        [HttpGet]
        [Route("getBranchExpenseStatusReport")]
        public async Task<IActionResult> GetBranchExpenseStatusReport(string financialYear, string fromDate, string toDate)
        {
            var expenseStatusReportResult = await _mediator.Send(new GetBranchExpenseStatusReportQuery
            {
                FinancialYear = financialYear,
                FromDate = fromDate,
                ToDate = toDate
            });
            if (!expenseStatusReportResult.IsSuccess)
            {
                return BadRequest(expenseStatusReportResult.FailureReason);
            }
            return Ok(expenseStatusReportResult.Output);
        }

        [HttpGet]
        [Route("getActualPOReport")]
        public async Task<IActionResult> GetActualPOReport(string fromDate, string toDate, string searchText)
        {
            var expenseStatusReportResult = await _mediator.Send(new GetActualPOReportQuery { FromDate = fromDate, ToDate = toDate, SearchText = searchText });
            if (!expenseStatusReportResult.IsSuccess)
            {
                return BadRequest(expenseStatusReportResult.FailureReason);
            }
            return Ok(expenseStatusReportResult.Output);
        }

        [HttpGet]
        [Route("GetRentBookingAndPaymentReport")]
        public async Task<IActionResult> GetRentBookingAndPaymentReport(string fromDate, string toDate, string searchText)
        {
            var expenseStatusReportResult = await _mediator.Send(new GetRentBookingAndPaymentReport { FromDate = fromDate, ToDate = toDate, SearchText = searchText });
            if (!expenseStatusReportResult.IsSuccess)
            {
                return BadRequest(expenseStatusReportResult.FailureReason);
            }
            return Ok(expenseStatusReportResult.Output);
        }

        [HttpGet]
        [Route("getDepositReport")]
        public async Task<IActionResult> GetDepositReport(string fromDate, string toDate, string searchText)
        {
            var expenseStatusReportResult = await _mediator.Send(new GetDepositReportQuery { FromDate = fromDate, ToDate = toDate, SearchText = searchText });
            if (!expenseStatusReportResult.IsSuccess)
            {
                return BadRequest(expenseStatusReportResult.FailureReason);
            }
            return Ok(expenseStatusReportResult.Output);
        }

        [HttpGet]
        [Route("getNewBranchGodownRequestStatusReport")]
        public async Task<IActionResult> GetNewBranchGodownRequestStatusReport(string fromDate, string toDate)
        {
            var newBranchGodownStatusReportResult = await _mediator.Send(new GetNewBranchGodownRequestStatusReportQuery { FromDate = fromDate, ToDate = toDate });
            if (!newBranchGodownStatusReportResult.IsSuccess)
            {
                return BadRequest(newBranchGodownStatusReportResult.FailureReason);
            }
            return Ok(newBranchGodownStatusReportResult.Output);
        }


        [HttpGet]
        [Route("getBranchGodownDetailReport")]
        public async Task<IActionResult> GetBranchGodownDetailReport(string fromDate, string toDate)
        {
            var newBranchGodownStatusReportResult = await _mediator.Send(new GetBranchGodownDetailReportQuery { FromDate = fromDate, ToDate = toDate });
            if (!newBranchGodownStatusReportResult.IsSuccess)
            {
                return BadRequest(newBranchGodownStatusReportResult.FailureReason);
            }
            return Ok(newBranchGodownStatusReportResult.Output);
        }


        [HttpGet]
        [Route("storeReplacementReport")]
        public async Task<IActionResult> GetStoreReplacementReport(string fromDate, string toDate, string searchText)
        {
            var replacementReportResult = await _mediator.Send(new GetStoreReplacementReportQuery
            {
                FromDate = fromDate,
                ToDate = toDate,
                SearchText = searchText
            });

            if (!replacementReportResult.IsSuccess)
            {
                return BadRequest(replacementReportResult.FailureReason);
            }

            return Ok(replacementReportResult.Output);
        }


        [HttpGet]
        [Route("actualPoMrnReport")]
        public async Task<IActionResult> GetActualPoMrnReport(string fromDate, string toDate, string searchText)
        {
            var replacementReportResult = await _mediator.Send(new GetActualPoMrnReportQuery
            {
                FromDate = fromDate,
                ToDate = toDate,
                SearchText = searchText
            });

            if (!replacementReportResult.IsSuccess)
            {
                return BadRequest(replacementReportResult.FailureReason);
            }

            return Ok(replacementReportResult.Output);
        }



    }
}
