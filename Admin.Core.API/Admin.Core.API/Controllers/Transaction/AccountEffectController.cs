using Admin.Core.Application.Features.Transaction.AccountEffect.Commands;
using Admin.Core.Application.Models.Transaction.AccountEffect;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Transaction
{
    [Route("api/accountEffect")]
    [ApiController]
    public class AccountEffectController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AccountEffectController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("addAccountEffect")]
        public async Task<IActionResult> AddAccountEffect(List<CreateAccountEffectModel> accountEffectModel)
        {
            var result = await _mediator.Send(new CreateAccountEffectCommand { Model = accountEffectModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }
    }
}
