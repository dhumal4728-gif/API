using Admin.Core.Application.Features.Admin.Menu.Commands;
using Admin.Core.Application.Features.Admin.Menu.Queries;
using Admin.Core.Application.Models.Admin.Menu;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/menuDetails")]
    [ApiController]
    public class MenuDetailsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MenuDetailsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllMenuList()
        {
            var result = await _mediator.Send(new GetAllMenuDetailsQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("{pageInsertId}")]
        public async Task<IActionResult> GetPageMenuById(int pageInsertId)
        {
            var result = await _mediator.Send(new GetMenuDetailsByIdQuery { Id = pageInsertId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("addPageInsert")]
        public async Task<IActionResult> AddMenu(CreateMenuModel model)
        {
            var result = await _mediator.Send(new CreateMenuCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);

        }

        [HttpPost]
        [Route("updatePageInsert")]
        public async Task<IActionResult> UpdateMenu(UpdateMenuModel model)
        {
            var result = await _mediator.Send(new UpdateMenuCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpDelete]
        [Route("deletePageInsert")]
        public async Task<IActionResult> DeleteMenu(int pageInsertId)
        {
            var result = await _mediator.Send(new RemoveMenuCommand { Id = pageInsertId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }
    }
}
