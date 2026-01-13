using Admin.Core.Application.Features.Admin.Area.Commands;
using Admin.Core.Application.Features.Admin.Area.Queries;
using Admin.Core.Application.Models.Admin.Area;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/area")]
    [ApiController]
    public class AreaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AreaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("addArea")]
        public async Task<IActionResult> AddArea(CreateAreaModel model)
        {
            var result = await _mediator.Send(new CreateAreaCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("updateArea")]
        public async Task<IActionResult> UpdateArea(UpdateAreaModel model)
        {
            var result = await _mediator.Send(new UpdateAreaCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAreaById(int id)
        {
            var result = await _mediator.Send(new GetAreaByIdQuery { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllAreas()
        {
            var result = await _mediator.Send(new GetAllAreaQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
