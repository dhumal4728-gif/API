using Admin.Core.Application.Features.Transaction.VoucherEntry.Commands;
using Admin.Core.Application.Models.Transaction.VoucherEntry;
using Admin.Core.Application.Services;
using Admin.Core.Infrastructure.Constants;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Text;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Transaction
{
    [Route("api/voucher")]
    [ApiController]
    public class VoucherEntryController: ControllerBase
    {
        public readonly IMediator _mediator;
        private readonly VoucherEntryService _voucherEntryService;
        public VoucherEntryController(IMediator mediator, VoucherEntryService voucherEntryService)
        {
            _mediator = mediator;
            _voucherEntryService = voucherEntryService;
        }

        [HttpPost]
        [Route("addVoucherEntry")]
        public async Task<IActionResult> AddVoucherEntry(CreateVoucherEntryModel addVoucherEntryModel)
        {
            var result = await _mediator.Send(new CreateVoucherEntryCommand { Model = addVoucherEntryModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("updateVoucherEntry")]
        public async Task<IActionResult> UpdateVoucherEntry(UpdateVoucherEntryModel voucherEntryModel)
        {
            var result = await _mediator.Send(new UpdateVoucherEntryCommand { Model = voucherEntryModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPut]
        [Route("updateVoucherEntryApprovalStatus")]
        public async Task<IActionResult> UpdateVoucherEntryApprovalStatus(int financeApprovalId, string financeApprovalDate, int statusId, int voucherEntryId)
        {
            var result = await _voucherEntryService.UpdateVoucherEntryApprovalStatus(financeApprovalId, financeApprovalDate, statusId, voucherEntryId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        //[HttpPost]
        //[Route("pagedList")]
        //public DataTableResponse GetPagedvoucharEntryList(DataTableRequest request, string financialYear, int branchId)
        //{
        //    var voucharEntry = _voucherEntryService.GetPageVoucherEntryDetailsList(request.Start, request.Length, request.Order[0].Column, request.Order[0].Dir, request.Search.Value, financialYear, branchId);
        //    return new DataTableResponse()
        //    {
        //        draw = voucharEntry != null ? request.Draw : 0,
        //        recordsTotal = voucharEntry != null ? voucharEntry.Select(x => x.TotalRecords).FirstOrDefault() : 0,
        //        recordsFiltered = voucharEntry != null ? voucharEntry.Select(x => x.TotalCount).FirstOrDefault() : 0,
        //        data = voucharEntry?.ToArray(),
        //        error = voucharEntry != null ? "" : "There was some error while getting data for Purchase Order page list "
        //    };
        //}

        [HttpGet]
        [Route("{voucherEntryId}")]
        public async Task<IActionResult> GetSelectedVoucherEntryDetails(int voucherEntryId)
        {
            var result = await _voucherEntryService.GetSelectedVoucherEntryDetails(voucherEntryId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //[HttpGet]
        //[Route("syncWebTransData")]
        //public async Task<IActionResult> SyncWebTransData(ImportType importType, string createdBy)
        //{
        //    var result = await _voucherEntryService.SyncWebTransData(importType, createdBy);
        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest();
        //    }
        //    return Ok();
        //}

        //[HttpGet]
        //[Route("getWebTransSyncedList")]
        //public async Task<IActionResult> GetWebTransSyncedList(string createdBy)
        //{
        //    var result = await _webTransSyncService.GetWebTransSyncedList(createdBy);
        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest();
        //    }
        //    return Ok(result.Output);
        //}
    }


}
