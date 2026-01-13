    using Admin.Core.Application.Features.Transaction.BillBooking.Commands;
using Admin.Core.Application.Models.Transaction.BillBooking;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Admin.Core.Application.Services;
using Admin.Core.Application.Features.Transaction.BillBooking.Queries;
using static Admin.Core.Infrastructure.Constants.SqlConstants;
using Admin.Core.Application.Features.Admin.DispatchRequest.Queries;

namespace Admin.Core.API.Controllers.Transaction
{
    [Route("api/billBooking")]
    [ApiController]
    public class BillBookingController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly BillBookingService _billBookingService;
        public BillBookingController(IMediator mediator, BillBookingService getGcDetailServices)
        {
            _mediator = mediator;
            _billBookingService = getGcDetailServices;
        }

        [HttpPost]
        [Route("addBillBooking")]
        public async Task<IActionResult> AddBillBooking(CreateBillBookingModel billBookingModel)
        {
            var result = await _mediator.Send(new CreateBillBookingCommand { Model = billBookingModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("updateBillBooking")]
        public async Task<IActionResult> UpdateBillBooking(UpdateBillBookingModel billBookingModel)
        {
            var result = await _mediator.Send(new UpdateBillBookingCommand { Model = billBookingModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPut]
        [Route("updateBillBookingApprovalStatus")]
        public async Task<IActionResult> UpdateBillBookingApprovalStatus(int reportingApprovalId, string reportingApprovalDate, int financeApprovalId, string financeApprovalDate, int statusId, int billBookingId)
        {
            var result = await _mediator.Send(new UpdateBillBookingApprovalCommand
            {
                ReportingApprovalId = reportingApprovalId,
                ReportingApprovalDate = reportingApprovalDate,
                FinanceApprovalId = financeApprovalId,
                FinanceApprovalDate = financeApprovalDate,
                StatusId = statusId,
                BillBookingId = billBookingId
            });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("getBillBookingInvoiceNo")]
        public async Task<IActionResult> GetBillBookingInvoiceNo(string financialYear)
        {
            var result = await _billBookingService.GetBillBookingInvoiceNo(financialYear);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getBillBookingInvoiceNoDetail")]
        public async Task<IActionResult> GetBillBookingInvoiceNoDetails(string invoiceNo, string materialReceivedNumber)
        {
            var result = await _billBookingService.GetBillBookingInvoiceNoDetails(invoiceNo, materialReceivedNumber);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getBillBookingVendor")]
        public async Task<IActionResult> GetBillBookingVendor()
        {
            var result = await _billBookingService.GetBillBookingVendor();
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getBillBookingViewList")]
        public async Task<IActionResult> GetBillBookingViewList(int loginBranchId)
        {
            var result = await _billBookingService.GetBillBookingViewList(loginBranchId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //show Bill Booking selected data info
        [HttpGet]
        [Route("getBillBookingSelectedList")]
        public async Task<IActionResult> GetBillBookingSelectedList(int billBookingId)
        {
            var result = await _mediator.Send(new GetBillBookingSelectedList { Id = billBookingId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        ////TBD: Implement paging api later
        //[HttpPost]
        //[Route("pagedList")]
        //public async Task<IActionResult> GetPagedBillBookingList(Pagination pagination)
        //{
        //    var result = await _mediator.Send(new GetPagedBillBookingList { Pagination = pagination });
        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest(result.FailureReason);
        //    }
        //    return Ok(result.Output);
        //}
        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetPagedBillBookingList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetBillBookingPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}