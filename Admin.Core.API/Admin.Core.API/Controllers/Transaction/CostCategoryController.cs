using Admin.Core.Application.Features.Transaction.CostCategory.Commands;
using Admin.Core.Application.Models.Transaction.CostCategory;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Transaction
{
    public class CostCategoryController: ControllerBase
    {
        private readonly IMediator _mediator;
            public CostCategoryController(IMediator mediator)
            {
                _mediator = mediator;
            }

        [HttpPost]
        [Route("addCostCategory")]
        public async Task<IActionResult> AddCostCategory(CreateCostCategoryModel chargeHeadModel)
        {
            var result = await _mediator.Send(new CreateCostCategoryCommand { Model = chargeHeadModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }
    }
}
