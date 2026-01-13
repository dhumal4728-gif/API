using Admin.Core.Application.Features.Admin.Item;
using Admin.Core.Application.Features.Admin.Item.Commands;
using Admin.Core.Application.Features.Admin.Item.Queries;
using Admin.Core.Application.Models.Admin.Item;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using static Admin.Core.Application.Features.Admin.Area.Queries.getDesignationItemlistQuery;
using static Admin.Core.Infrastructure.Constants.SqlConstants;
namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/item")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ItemService _itemService;

        public ItemController(IMediator mediator, ItemService itemService)
        {
            _mediator = mediator;
            _itemService = itemService;

        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetItems()
        {
            var result = await _mediator.Send(new GetAllItemQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getItemAssetCode")]
        public async Task<IActionResult> GetItemAssetCode(int branchId, int categoryId, int subCategoryId, int itemId)
        {
            var result = _itemService.GetItemAssetCode(branchId, categoryId, subCategoryId, itemId).Result;
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getItemsAssignedToBranch")]
      
        public async Task<IActionResult> GetItemsAssignedToBranch(int branchId, int categoryId, int subCategoryId)
        {
            var result = await _itemService.GetItemsAssignedToBranch(branchId, categoryId, subCategoryId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }



        [HttpGet]
        [Route("getDesignationItemlist")]
        public async Task<IActionResult> getDesignationItemlist()
        {
            var result = await _mediator.Send(new GetDesignationItemlistQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("{itemId}")]
        public async Task<IActionResult> GetItemById(int itemId)
        {
            var result = await _mediator.Send(new GetItemByIdQuery { Id = itemId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("addItem")]
        public async Task<IActionResult> AddItem(CreateItemModel model)
        {
            var result = await _mediator.Send(new CreateItemCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("updateItem")]
        public async Task<IActionResult> UpdateItem(UpdateItemModel model)
        {
            var result = await _mediator.Send(new UpdateItemCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpDelete]
        [Route("deleteItem/{itemId}")]
        public async Task<IActionResult> DeleteItem(int itemId)
        {
            var result = await _mediator.Send(new RemoveItemCommand { Id = itemId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetPagedItemList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetItemPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("updateDesignationItem")]
        public async Task<IActionResult> updateDesignationItem(DesignationRoleItemModel model)
        {
            var result = await _mediator.Send(new UpdateDesignationItemCommand { Model = model });
            //var result = await _itemService.UpdateDesignationItemMapping( Model = model);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

        [HttpPost]
        [Route("addDesignationItem")]
        public async Task<IActionResult> AddDesignationItems(DesignationRoleItemModel model)
        {
            var result = await _mediator.Send(new AddDesignationItemsCommand { Model = model });
            //var result = await _itemService.UpdateDesignationItemMapping(Model = model);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess);
        }

    }
}

