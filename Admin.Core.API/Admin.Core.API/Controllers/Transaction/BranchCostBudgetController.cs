using Admin.Core.Application.Features.Transaction.BranchCostBudget;
using Admin.Core.Application.Features.Transaction.BranchCostBudget.Commands; 
using Admin.Core.Application.Models.Transaction.BranchCostBudget;
using Admin.Core.Application.Services;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Transaction
{
    [Route("api/BranchCostBudget")]
    [ApiController]
    public class BranchCostBudgetController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BranchCostBudgetController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("addBranchCostBudget")]
        public async Task<IActionResult> AddBillPayment(CreateBranchCostBudgetModel branchCostBudgetModel)
        {
            var result = await _mediator.Send(new CreateBranchCostBudgetCommand { Model = branchCostBudgetModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("updateBranchCostBudget")]
        public async Task<IActionResult> UpdateBillPayment(CreateBranchCostBudgetModel chargeHeadModel)
        {
            var result = await _mediator.Send(new UpdateBranchCostBudgetCommand { Model = chargeHeadModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("pagedList")]
        public async Task<IActionResult> GetPagedBillPaymentList(MasterPagination pagination)
        {
            var result = await _mediator.Send(new GetBranchCostPagedListQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetBillPaymentById(int id)
        {
            var result = await _mediator.Send(new GetBranchCostByIdQuery { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);

        }
    }
}
