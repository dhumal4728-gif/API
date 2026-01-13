using Admin.Core.Application.Features.Admin.Category.Queries;
using Admin.Core.Application.Features.Admin.SubCategory.Commands;
using Admin.Core.Application.Features.Admin.SubCategory.Queries;
using Admin.Core.Application.Models.Admin.SubCategory;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/subCategory")]
    [ApiController]
    public class SubCategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SubCategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("add")]
        public async Task<IActionResult> Add(CreateSubCategoryModel model)
        {
            var result = await _mediator.Send(new CreateSubCategoryCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("update")]
        public async Task<IActionResult> Update(UpdateSubCategoryModel model)
        {
            var result = await _mediator.Send(new UpdateSubCategoryCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetCategoryId(int id)
        {
            var result = await _mediator.Send(new GetSubCategoryByIdQuery { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var result = await _mediator.Send(new RemoveSubCategoryCommand { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllSubCategory()
        {
            var result = await _mediator.Send(new GetAllSubCategoryQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
