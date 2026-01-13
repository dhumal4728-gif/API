using Admin.Core.Application.Features.Admin.BranchUserMaster.Commands;
using Admin.Core.Application.Features.Admin.BranchUserMaster.Queries;
using Admin.Core.Application.Models.Admin.BranchUsers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/branchUsers")]
    [ApiController]
    public class BranchUsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchUsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("addBranchUser")]
        public async Task<IActionResult> AddBranchUser(CreateBranchUserModel branch)
        {
            var result = await _mediator.Send(new CreateBranchUserCommand { Model = branch });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("updateBranchUser")]
        public async Task<IActionResult> UpdateBranchUser(UpdateBranchUserModel model)
        {
            var result = await _mediator.Send(new UpdateBranchUserCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("branchUserslist")]
        public async Task<IActionResult> GetAllBrancheUsers()
        {
            var result = await _mediator.Send(new GetAllBranchUsersQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getBranchUsers/{id}")]
        public async Task<IActionResult> GetBranchUserById(int id)
        {
            var result = await _mediator.Send(new GetBranchUserByIdQuery { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpDelete]
        [Route("deleteBranchUser/{branchId}")]
        public async Task<IActionResult> DeleteBranchUser(int branchId)
        {
            var result = await _mediator.Send(new RemoveBranchUserCommand { Id = branchId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }
    }
}
