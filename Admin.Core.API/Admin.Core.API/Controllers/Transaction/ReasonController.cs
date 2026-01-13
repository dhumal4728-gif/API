using Admin.Core.Application.Features.Transaction.CostCategory.Commands;
using Admin.Core.Application.Features.Transaction.Reason.Commands;
using Admin.Core.Application.Models.Transaction.Reason;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Transaction
{
    public class ReasonController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ReasonController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("addReason")]
        public async Task<IActionResult> AddReason(CreateReasonModel addReasonModel)
        {
            var result = await _mediator.Send(new CreateReasonCommand { Model = addReasonModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }
    }
}
