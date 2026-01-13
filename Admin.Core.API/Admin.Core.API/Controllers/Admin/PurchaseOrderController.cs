using Admin.Core.Application.Features.Admin.Branch.Queries;
using Admin.Core.Application.Features.Admin.PurchaseOrder.Commands;
using Admin.Core.Application.Features.Admin.PurchaseOrder.Queries;
using Admin.Core.Application.Models.Admin.PurchaseOrder;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/purchaseorder")]
    [ApiController]
    public class PurchaseOrderController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PurchaseOrderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("addPurchaseOrder")]
        public async Task<IActionResult> AddPurchaseOrder(CreatePurchaseOrderModel purchaseorder)
        {
            var result = await _mediator.Send(new CreatePurchaseOrderCommand { Model = purchaseorder });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("updatePurchaseOrder")]
        public async Task<IActionResult> UpdatePurchaseOrder(UpdatePurchaseOrderModel purchaseorder)
        {
            var result = await _mediator.Send(new UpdatePurchaseOrderCommand { Model = purchaseorder });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpDelete]
        [Route("deletePurchaseOrder")]
        public async Task<IActionResult> DeletePurchaseOrder(int purchaseorderId)
        {
            var result = await _mediator.Send(new DeletePurchaseOrderCommand { Id = purchaseorderId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllPrchaseOrder(string financialYear)
        {
            var result = await _mediator.Send(new GetAllPurchaseOrderQuery { FinancialYear = financialYear });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("{purchaseorderId}")]
        public async Task<IActionResult> GetPurchaseOrder(int purchaseorderId)
        {
            var result = await _mediator.Send(new GetPurchaseOrderByIdQuery { Id = purchaseorderId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetAllPurchaseOrderPaging(Pagination pagination)
        {
            var result = await _mediator.Send(new GetPurchaseOrderPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("unusedPoNoList")]
        public async Task<IActionResult> GetPurchaseOrderNumber(string createdBy)
        {
            var result = await _mediator.Send(new GetPurchaseOrderNumberQuery { createdBy = createdBy });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);

        }
        [HttpGet]
        [Route("poApprovalList")]
        public async Task<IActionResult> GetPOApprovalList(int approvalOfficerId)
        {
            var result = await _mediator.Send(new GetPurchaseApprovalListQuery { approvalOfficerId = approvalOfficerId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("poApprovalDetails")]
        public async Task<IActionResult> GetPOApprovalDetails(int purchaseOrderId, string mode)
        {
            var result = await _mediator.Send(new GetPurchaseApprovalDetailsQuery { purchaseOrderId = purchaseOrderId , mode= mode});
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
        [HttpGet]
        [Route("approveRejectPO")]
        public async Task<IActionResult> ApproveRejectPuchaseOrder(int purchaseorderId, int status, string remarks, string modifiedBy)
        {
            var result = await _mediator.Send(new UpdateApproveRejectPOCommand { purchaseorderId = purchaseorderId,
                status = status ,
                remarks=remarks,
                modifiedBy=modifiedBy});
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("poMaterialDetails")]
        public async Task<IActionResult> POMaterialDetails(int purchaseOrderId)
        {
            var result = await _mediator.Send(new GetPOMaterialReceivedDetailsQuery
            {
                purchaseOrderId = purchaseOrderId,
                 
            });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }


        //[HttpPost]
        //[Route("pagedList")]
        //public DataTableResponse GetPagedPOList(DataTableRequest request, string financialYear, string createdBy)
        //{
        //    var purchaseorders = _purchaseorder.GetPagedPurchaseOrderList(request.Start, request.Length, request.Order[0].Column, request.Order[0].Dir, request.Search.Value, financialYear, createdBy);
        //    return new DataTableResponse()
        //    {
        //        draw = purchaseorders != null ? request.Draw : 0,
        //        recordsTotal = purchaseorders != null ? purchaseorders.Select(x => x.TotalRecords).FirstOrDefault() : 0,
        //        recordsFiltered = purchaseorders != null ? purchaseorders.Select(x => x.TotalCount).FirstOrDefault() : 0,
        //        data = purchaseorders?.ToArray(),
        //        error = purchaseorders != null ? "" : "There was some error while getting data for Purchase Order page list "
        //    };
        //}



        //[HttpGet]
        //[Route("poMaterialDetails")]
        //public async Task<IActionResult> POMaterialDetails(int purchaseOrderId)
        //{
        //    var purchaseorderResult = _purchaseorder.GetPOMaterialReceivedDetails(purchaseOrderId);
        //    if (!purchaseorderResult.IsSuccess)
        //    {
        //        return BadRequest(purchaseorderResult.FailureReason);
        //    }
        //    return Ok(purchaseorderResult.Output);
        //}

        //[HttpGet]
        //[Route("itemHistory")]
        //public async Task<IActionResult> GetItemHistory(int itemId, string financialYear)
        //{
        //    var itemHistoryItems = _purchaseorder.GetItemHistory(itemId, financialYear);
        //    return Ok(itemHistoryItems);
        //}


    }
}
