using Admin.Core.Application.Features.Transaction.BillPayment;
using Admin.Core.Application.Models.Transaction.BillPayment;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Admin.Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Transaction.BillBooking.Queries;
using Admin.Core.Application.Features.Transaction.BillPayment.Queries;

namespace Admin.Core.API.Controllers.Transaction
{
    [Route("api/BillPayment")]
    [ApiController]
    public class BillPaymentController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly BillPaymentService _billPaymentService;
        public BillPaymentController(IMediator mediator, BillPaymentService getGcDetailServices)
        {
            _mediator = mediator;
            _billPaymentService = getGcDetailServices;
        }

        [HttpPost]
        [Route("addBillPayment")]
        public async Task<IActionResult> AddBillPayment(CreateBillPaymentModel billPaymentModel)
        {
            var result = await _mediator.Send(new CreateBillPaymentCommand { Model = billPaymentModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("getBillPaymentVendorList")]
        public async Task<IActionResult> GetBillPaymentVendorList()
        {
            var result = await _billPaymentService.GetBillPaymentVendorList();
            return Ok(result.Output);
        }

        //show Get Bill Payment VendorList data info
        [HttpGet]
        [Route("getBillPaymentBookingNoList")]
        public async Task<IActionResult> GetBillPaymentBookingNoList(string vendorId, string financialYear)
        {
            var result = await _billPaymentService.GetBillPaymentBookingNoList(vendorId, financialYear);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //show Get Advance against PO List data info
        [HttpGet]
        [Route("getAdvancePONumberList")]
        public async Task<IActionResult> GetAdvancePONumberList(int vendorId, string financialYear)
        {
            var result = await _billPaymentService.GetAdvancePONumberList(vendorId, financialYear);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //show Get Advance against Bill booking data info
        [HttpGet]
        [Route("getOnAccountBillBookingNoList")]
        public async Task<IActionResult> GetOnAccountBillBookingNoList(int vendorId, string financialYear)
        {
            var result = await _billPaymentService.GetOnAccountBillBookingNoList(vendorId, financialYear);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //[HttpPost]
        //[Route("pagedList")]
        //public DataTableResponse GetPagedBillPaymentList(DataTableRequest request, string financialYear, int branchId)
        //{
        //    var billPayment = _billPaymentService.GetPageBillPaymentDetailsList(request.Start, request.Length, request.Order[0].Column, request.Order[0].Dir, request.Search.Value, financialYear, branchId);
        //    return new DataTableResponse()
        //    {
        //        draw = billPayment != null ? request.Draw : 0,
        //        recordsTotal = billPayment != null ? billPayment.Select(x => x.TotalRecords).FirstOrDefault() : 0,
        //        recordsFiltered = billPayment != null ? billPayment.Select(x => x.TotalCount).FirstOrDefault() : 0,
        //        data = billPayment?.ToArray(),
        //        error = billPayment != null ? "" : "There was some error while getting data for Purchase Order page list "
        //    };
        //}

        //show Bill Payment selected data info
        [HttpGet]
        [Route("getBillPaymentSelectedList")]
        public async Task<IActionResult> GetBillPaymentSelectedList(int billPaymentId)
        {
            var result = await _mediator.Send(new GetBillPaymentSelectedList { Id = billPaymentId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //show Branch BillBooking List selected data info
        [HttpGet]
        [Route("getBranchBillBookingList")]
        public async Task<IActionResult> GetBranchBillBookingList()
        {
            var result = await _billPaymentService.GetBranchBillBookingList();
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetPagedBillPaymentList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetPagedBillPaymentQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
