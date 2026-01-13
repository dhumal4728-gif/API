using Admin.Core.Application.Features.Admin.BranchPhysicalStock.Commands;
using Admin.Core.Application.Features.Admin.BranchPhysicalStock.Queries;
using Admin.Core.Application.Features.Admin.BranchStock.Commands;
using Admin.Core.Application.Features.Admin.BranchStock.Queries;
using Admin.Core.Application.Models.Admin.BranchPhysicalStock;
using Admin.Core.Application.Models.Admin.BranchStock;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/branchItemStock")]
    [ApiController]
    public class BranchItemStockController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchItemStockController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("addBranchStock")]
        public async Task<IActionResult> AddBranchStock(CreateBranchStockModel stockModel)
        {
            var result = await _mediator.Send(new CreateBranchStockCommand { Model = stockModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("updateBranchStock")]
        public async Task<IActionResult> UpdateBranchStock(UpdateBranchStockModel stockModel)
        {
            var result = await _mediator.Send(new UpdateBranchStockCommand { Model = stockModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("getBranchStockById")]
        public async Task<IActionResult> GetBranchStockById(int branchStockId)
        {
            var result = await _mediator.Send(new GetBranchStockByIdQuery { Id = branchStockId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("pagination")]
        public async Task<IActionResult> GetPagedBranchStockList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetBranchStockPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("saveBranchPhysicalStockDetails")]
        public async Task<IActionResult> SaveBranchPhysicalStockDetails(List<CreateBranchPhysicalStockModel> model)
        {
            var result = await _mediator.Send(new CreateBranchPhysicalStockCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("checkEntryExistsForBranchPhysicalStock")]
        public async Task<IActionResult> CheckEntryExistsForBranchPhysicalStock(int branchId, string financialYear)
        {
            var result = await _mediator.Send(new CheckEntryExistsForBranchPhysicalStockQuery { BranchId = branchId, FinancialYear = financialYear });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
