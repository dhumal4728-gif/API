using Admin.Core.Application.Features.Admin.Branch.Commands;
using Admin.Core.Application.Features.Admin.Branch.Queries;
using Admin.Core.Application.Models.Admin.Branch;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/branch")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("addBranch")]
        public async Task<IActionResult> AddBranch(CreateBranchModel branch)
        {
            var result = await _mediator.Send(new CreateBranchCommand { Model = branch });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("updateBranch")]
        public async Task<IActionResult> UpdateBranch(UpdateBranchModel branch)
        {
            var result = await _mediator.Send(new UpdateBranchCommand { Model = branch });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("{branchId}")]
        public async Task<IActionResult> GetBranch(int branchId)
        {
            var result = await _mediator.Send(new GetBranchByIdQuery { Id = branchId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpDelete]
        [Route("{branchId}")]
        public async Task<IActionResult> RemoveBranch(int branchId)
        {
            var result = await _mediator.Send(new RemoveBranchCommand { Id = branchId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllBranches()
        {
            var result = await _mediator.Send(new GetAllBranchQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }

            //Remember: Add code for memory cache
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetAllBranchPaging(Pagination pagination)
        {
            var result = await _mediator.Send(new GetBranchPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
