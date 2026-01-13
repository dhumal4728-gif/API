using Admin.Core.Application.Features.Admin.GoodsReceived.Commands;
using Admin.Core.Application.Features.Admin.GoodsReceived.Queries;
using Admin.Core.Application.Features.Admin.PurchaseOrder.Queries;
using Admin.Core.Application.Features.Admin.UniqueAssetCode.Commands;
using Admin.Core.Application.Features.Admin.UniqueAssetCode.Queries;
using Admin.Core.Application.Models.Admin.GoodsReceived;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/goodsReceived")]
    [ApiController]
    public class GoodsReceivedController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GoodsReceivedController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("addMaterial")]
        public async Task<IActionResult> AddMaterialsReceived(CreateGoodsReceivedModel model)
        {
            var result = await _mediator.Send(new CreateGoodsReceivedCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }
        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllMaterialsReceived(string financialYear)
        {
            var result = await _mediator.Send(new GetAllGoodsReceivedDetailsQuery { FinancialYear = financialYear });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetPagedBranchList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetGoodsReceivedPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("materialDetails")]
        public async Task<IActionResult> GetMaterialsReceivedDetails(int id, int branchId)
        {
            var result = await _mediator.Send(new GetGoodsReceivedDetailsQuery { Id = id, BranchId = branchId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("latestMatRecNo")]
        public async Task<IActionResult> GetLatestMaterialReceivedNumber()
        {
            var result = await _mediator.Send(new GetLatestMaterialRecdNoQuery());
            return Ok(result.Output);
        }
    }
}
