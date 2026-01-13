using Admin.Core.Application.Features.Admin.MainGroup.Commands;
using Admin.Core.Application.Features.Admin.MainGroup.Queries;
using Admin.Core.Application.Models.Admin.MainGroup;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/mainGroup")]
    [ApiController]
    public class MainGroupController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MainGroupController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllMainGroup()
        {
            var result = await _mediator.Send(new GetAllMainGroupQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("{mainGroupId}")]
        public async Task<IActionResult> GetMainGroupById(int mainGroupId)
        {
            var result = await _mediator.Send(new GetMainGroupByIdQuery { Id = mainGroupId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("addMainGroup")]
        public async Task<IActionResult> AddMainGroup(CreateMainGroupModel model)
        {
            var result = await _mediator.Send(new CreateMainGroupCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("updateMainGroup")]
        public async Task<IActionResult> UpdateMainGroup(UpdateMainGroupModel model)
        {
            var result = await _mediator.Send(new UpdateMainGroupCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpDelete]
        [Route("deleteMainGroup")]
        public async Task<IActionResult> DeleteMainGroup(int mainGroupId)
        {
            var result = await _mediator.Send(new RemoveMainGroupCommand { Id = mainGroupId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }
    }
}
