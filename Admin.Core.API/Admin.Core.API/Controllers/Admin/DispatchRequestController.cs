using Admin.Core.Application.Features.Admin.DispatchRequest.Commands;
using Admin.Core.Application.Features.Admin.DispatchRequest.Queries;
using Admin.Core.Application.Features.Admin.GoodsReceived.Queries;
using Admin.Core.Application.Models.Admin.DispatchRequest;
using Admin.Core.Application.Services;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/dispatchRequest")]
    [ApiController]
    public class DispatchRequestController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly DispatchRequestService _dispatchRequestService;
        private readonly INotificationService _notificationService;

        public DispatchRequestController(IMediator mediator, DispatchRequestService dispatchRequestService, INotificationService notificationService)
        {
            _notificationService = notificationService;
            _dispatchRequestService = dispatchRequestService;
            _mediator = mediator;
        }

        [HttpPost]
        [Route("list")]
        public async Task<IActionResult> GetDispatchRequestAdminApprovalList(Pagination pagination)
        {
            var result = await _dispatchRequestService.GetDispatchRequestAdminApprovalList(pagination);
         
            return Ok(result);
        }


        [HttpPost]
        [Route("addDispatchRequest")]
        public async Task<IActionResult> AddDispatchRequest(CreateDispatchRequestModel dispatchRequestModel)
        {
            var result = await _mediator.Send(new CreateDispatchRequestCommand { Model = dispatchRequestModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }

//#if DEBUG
//#else
//                  if (dispatchRequestModel.IsVisitingCardRequest)
//                        {
//                            BackgroundJob.Enqueue(() => _notificationService.SendNotification(EventType.VisitingCard, new EmailModel()
//                            {
//                                Id = dispatchRequestModel.ContactId.ToString(),
//                                OrderNumber = dispatchRequestModel.RequisitionId.ToString()
//                            }));
//                        }
//#endif

            //CHECKING IF THE ENTIRE DISPATCH REQUEST AND ALL IT'S ITEMS ARE REJECTED
            //if (dispatchRequestModel.RequisitionStatus == 3)
            //{
            //    BackgroundJob.Enqueue(() => _notificationService.SendNotification(EventType.DispatchRejected, new EmailModel()
            //    {
            //        OrderNumber = Convert.ToString(dispatchRequestModel.RequisitionId)
            //    }));
            //}
            //else
            //{
            //    BackgroundJob.Enqueue(() => _notificationService.SendNotification(EventType.DispatchSave, new EmailModel()
            //    {
            //        OrderNumber = Convert.ToString(dispatchRequestModel.RequisitionId)
            //    }));
            //}

            return Ok(result.Output);
        }

        [HttpGet]
        [Route("dispatchDetails")]
        public async Task<IActionResult> GetDispatchRequestDetails(string userRoleIds, int branchId, int requisitionId, string createdBy)
        {
            var result = await _dispatchRequestService.GetDispatchRequestDetails(userRoleIds, branchId, requisitionId, createdBy);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("{requisitionId}")]
        public async Task<IActionResult> GetDispatchRequest(int requisitionId, string adminId, int dispatchRequestId)
        {
            var result = await _dispatchRequestService.GetDispatchRequestById(requisitionId, adminId, dispatchRequestId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("dispatchMatDetails")]
        public async Task<IActionResult> GetDispatchMaterialDetails(int requisitionId, int dispatchRequestId)
        {
            var result = await _dispatchRequestService.GetDispatchedMaterialReceived(requisitionId, dispatchRequestId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetPagedDispatchRequestList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetDispatchRequestPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("updateDispatchRequest")]
        public async Task<IActionResult> UpdateDispatchRequestStatus(List<UpdateDispatchRequestStatusModel> dispatchRequestModel, bool isMultipleBranchDispatch)
        {
            var result = await _mediator.Send(new UpdateDispatchRequestStatusCommand
            {
                Model = dispatchRequestModel,
                IsMultipleBranchDispatch = isMultipleBranchDispatch
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }

//#if DEBUG
//#else
//                        BackgroundJob.Enqueue(() => _notificationService.SendNotification(EventType.DispatchSuccess, new EmailModel()
//                        {
//                            OrderNumber = Convert.ToString(dispatchRequestModel.Select(x => x.RequisitionId).FirstOrDefault()),
//                            DocketGcNumber = dispatchRequestModel.Select(x => x.DocketGcNumber).FirstOrDefault()
//                        }));
//#endif
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getItemUacCode")]
        public async Task<IActionResult> GetItemWiseUACCode()//int categoryId, int subCategoryId, int itemId
        {
            var result = await _dispatchRequestService.GetItemWiseUACCode();//categoryId, subCategoryId, itemId
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }


        [HttpGet]
        [Route("updateChallanStatus")]
        public async Task<IActionResult> UpdateDispatchChallanStatus(int dispatchRequestId)
        {
            await _dispatchRequestService.UpdateChallanPrintedStatus(dispatchRequestId);
            return Ok();
        }
    }
}