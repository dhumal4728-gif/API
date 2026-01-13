using Admin.Core.Application.Features.Admin.SubGroup1.Commands;
using Admin.Core.Application.Features.Admin.SubGroup1.Queries;
using Admin.Core.Application.Features.Admin.SubGroup2.Commands;
using Admin.Core.Application.Features.Admin.SubGroup2.Queries;
using Admin.Core.Application.Models.Admin.SubGroup;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/subGroup")]
    [ApiController]
    public class SubGroupController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SubGroupController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllSubGroupList(string groupType)
        {
            var result = groupType?.ToLower() == "subgroup1" ? await _mediator.Send(new GetAllSubGroup1Query())
                                                  : await _mediator.Send(new GetAllSubGroup2Query());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getSubGroup")]
        public async Task<IActionResult> GetSubGroupById(int id, string groupType)
        {
            var result = groupType?.ToLower() == "subgroup1" ? await _mediator.Send(new GetSubGroup1ByIdQuery { Id = id })
                                                  : await _mediator.Send(new GetSubGroup2ByIdQuery { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("addSubGroup1")]
        public async Task<IActionResult> AddSubGroup1(CreateSubGroup1Model model)
        {
            var result = await _mediator.Send(new CreateSubGroup1Command { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("updateSubGroup1")]
        public async Task<IActionResult> UpdateSubGroup1(UpdateSubGroup1Model model)
        {
            var result = await _mediator.Send(new UpdateSubGroup1Command { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("addSubGroup2")]
        public async Task<IActionResult> AddSubGroup2(CreateSubGroup2Model model)
        {
            var result = await _mediator.Send(new CreateSubGroup2Command { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("updateSubGroup2")]
        public async Task<IActionResult> UpdateSubGroup2(UpdateSubGroup2Model model)
        {
            var result = await _mediator.Send(new UpdateSubGroup2Command { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("removeGroup")]
        public async Task<IActionResult> RemoveSubGroup(int id, string groupType)
        {
            var result = await _mediator.Send(new RemoveSubGroupCommand { Id = id, GroupType = groupType });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }
    }
}
