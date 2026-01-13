using Admin.Core.Application.Features.Admin.Vendor.Commands;
using Admin.Core.Application.Features.Admin.Vendor.Queries;
using Admin.Core.Application.Models.Admin.Vendor;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/vendor")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VendorController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllVendors()
        {
            var result = await _mediator.Send(new GetAllVendorQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("{vendorId}")]
        public async Task<IActionResult> GetVendorById(int vendorId)
        {
            var result = await _mediator.Send(new GetVendorByIdQuery { Id = vendorId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);

        }

        [HttpGet]
        [Route("GetVendorAndAttachmentById/{vendorId}")]
        public async Task<IActionResult> GetVendorAndAttachmentById(int vendorId)
        {
            var result = await _mediator.Send(new GetVendorAndAttachmentsByIdQuery { Id = vendorId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);

        }

        [HttpPost]
        [Route("addVendor")]
        public async Task<IActionResult> AddVendor(CreateVendorModel vendor)
        {
            var result = await _mediator.Send(new CreateVendorCommand { Model = vendor });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("saveVendorAttachment")]
        public async Task<IActionResult> saveVendorAttachment(VendorAttachmentModel[] vendorAttachments)
        {
            var result = await _mediator.Send(new SaveVendorAttachmentCommand { Model = vendorAttachments });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("updateVendor")]
        public async Task<IActionResult> UpdateVendor(UpdateVendorModel vendor)
        {
            var result = await _mediator.Send(new UpdateVendorCommand { Model = vendor });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpDelete]
        [Route("deleteVendor")]
        public async Task<IActionResult> DeleteVendor(int vendorId)
        {
            var result = await _mediator.Send(new RemoveVendorCommand { Id = vendorId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("pagedList")]
        public async Task<IActionResult> GetPagedVendorList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetVendorPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("vendorLedgerList")]
        public async Task<IActionResult> GetVendorsLedgerList()
        {
            var result = await _mediator.Send(new GetVendorLedgerListQuery { });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
