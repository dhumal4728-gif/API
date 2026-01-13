using Admin.Core.Application.Features.Admin.UniqueAssetCode.Commands;
using Admin.Core.Application.Features.Admin.UniqueAssetCode.Queries;
using Admin.Core.Application.Models.Admin.GoodsReceived;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class UniqueAssetCodeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UniqueAssetCodeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("getUniqueAssetCode")]
        public async Task<IActionResult> GetUniqueAssetCode(string orderNumber)
        {
            var result = await _mediator.Send(new GetUniqueAssetCodeQuery { OrderNumber = orderNumber });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("generateUniqueAssetCode")]
        public async Task<IActionResult> GenerateUniqueAssetCodeDetails(CreateUniqueAssetCodeModel model)
        {
            var result = await _mediator.Send(new CreateUniqueAssetCodeCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpGet]
        [Route("paging")]
        public async Task<IActionResult> GetUniqueAssetCodePaging()
        {
            var result = await _mediator.Send(new GetUniqueAssetCodePagingQuery {   });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
