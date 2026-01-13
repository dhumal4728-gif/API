using Admin.Core.Application.Features.Admin.Ledger.Commands;
using Admin.Core.Application.Features.Admin.Ledger.Queries;
using Admin.Core.Application.Models.Admin.Ledger;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/ledger")]
    [ApiController]
    public class LedgerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LedgerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllLedger()
        {
            var result = await _mediator.Send(new GetAllLedgerQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("{ledgerId}")]
        public async Task<IActionResult> GetLedger(int ledgerId)
        {
            var result = await _mediator.Send(new GetLedgerByIdQuery { Id = ledgerId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("addLedger")]
        public async Task<IActionResult> AddLedger(CreateLedgerModel ledger)
        {
            var result = await _mediator.Send(new CreateLedgerCommand { Model = ledger });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("updateLedger")]
        public async Task<IActionResult> UpdateLedger(UpdateLedgerModel ledger)
        {
            var result = await _mediator.Send(new UpdateLedgerCommand { Model = ledger });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpDelete]
        [Route("deleteLedger")]
        public async Task<IActionResult> DeleteLedger(int ledgerId)
        {
            var result = await _mediator.Send(new RemoveLedgerCommand { Id = ledgerId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetPagedLedgerList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetLedgerPagedQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
