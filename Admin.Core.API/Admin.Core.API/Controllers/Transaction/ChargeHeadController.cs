using Admin.Core.Application.Features.Admin.Vendor.Queries;
using Admin.Core.Application.Features.Transaction.ChargeHead.Commands;
using Admin.Core.Application.Features.Transaction.ChargeHead.Query;
using Admin.Core.Application.Models.Transaction.ChargeHead;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Transaction
{
    [Route("api/ChargeHead")]
    [ApiController]
    public class ChargeHeadController: ControllerBase
    {
        private readonly IMediator _mediator;
        public ChargeHeadController(IMediator mediator)
        {
            _mediator = mediator;
        }
        
        [HttpPost]
        [Route("addChargeHead")]
        public async Task<IActionResult> AddChargeHead(CreateChargeHeadModel chargeHeadModel)
        {
            var result = await _mediator.Send(new CreateChargeHeadCommand { Model = chargeHeadModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("updateChargeHead")]
        public async Task<IActionResult> UpdateChargeHead(CreateChargeHeadModel chargeHeadModel)
        {
            var result = await _mediator.Send(new UpdateChargeHeadCommand { Model = chargeHeadModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("pagedList")]
        public async Task<IActionResult> GetPagedChargeheadList(MasterPagination pagination)
        {
            var result = await _mediator.Send(new GetPageListQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("{chargeHeadId}")]
        public async Task<IActionResult> GetChargeHeadById(int chargeHeadId)
        {
            var result = await _mediator.Send(new GetChargeHeadByIdQuery { Id = chargeHeadId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);

        }
    }

}
