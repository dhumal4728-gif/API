using Admin.Core.Application.Features.Admin.Requisition.Commands;
using Admin.Core.Application.Features.Admin.Requisition.Queries;
using Admin.Core.Application.Models.Admin.Requisition;
using Admin.Core.Application.Models.Common;
using Admin.Core.Application.Services;
using Admin.Core.Domain.Core;
using Admin.Core.Infrastructure.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequisitionController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly RequisitionService _requisitionService;
        private readonly INotificationService _notificationService;
        private readonly IExecutionContext _executionContext;
        private readonly EmailService _emailService;
        public RequisitionController(IMediator mediator, RequisitionService requisitionService, EmailService emailService, INotificationService notificationService, IExecutionContext executionContext)
        {
            _notificationService = notificationService;
            _requisitionService = requisitionService;
            _mediator = mediator;
            _emailService = emailService;
            _executionContext = executionContext;
        }

        [HttpPost]
        [Route("addRequisition")]
        public async Task<IActionResult> AddRequisition(CreateRequisitionModel model)
        {
            var result = await _mediator.Send(new CreateRequisitionCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }

            //BackgroundJob.Enqueue(() => _notificationService.SendNotification(EventType.RequisitionSuccess, new EmailModel()
            //{
            //    OrderNumber = Convert.ToString(result.Output)
            //}));
            return Ok(result.Output);
            //return Ok(((Tuple<int, string>)result.Output).Item2);
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllRequisition(string financialYear)
        {
            var result = await _mediator.Send(new GetAllRequisitionQuery { FinancialYear = financialYear });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetRequisitionById(int id)
        {
            var result = await _mediator.Send(new GetRequisitionByIdQuery { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("updateRequisition")]
        public async Task<IActionResult> UpdateRequisition(UpdateRequisitionModel model)
        {
            var result = await _mediator.Send(new UpdateRequisitionCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("removeRequisition")]
        public async Task<IActionResult> RemoveRequisition(int id)
        {
            var result = await _mediator.Send(new RemoveRequisitionCommand { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("pagination")]
        public async Task<IActionResult> GetRequisitionPagedList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetRequisitionPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("requisitionApprovalList")]
        public async Task<IActionResult> GetRequisitionApprovalList(int approvalOfficerId, int branchId, int statusId)
        {
            var purchaseorder = await _requisitionService.GetRequisitionApprovalList(approvalOfficerId, branchId, statusId);
            return Ok(purchaseorder);
        }

        [HttpPost]
        [Route("approveRejectRequisition")]
        public async Task<IActionResult> ApproveRejectRequisition(int requisitionId, int status, string remarks, bool isVisitingCardRequest = false, int contactId = 0, int approvalOfficeId = 0, string requestChangedBy = "")
        {
            var result = await _requisitionService.ApproveRejectRequisition(requisitionId, status, remarks, approvalOfficeId, requestChangedBy);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }

            //if (status == 2)
            //{
            //    if (isVisitingCardRequest)
            //    {
            //        BackgroundJob.Enqueue(() => _notificationService.SendNotification(EventType.VisitingCard, new EmailModel()
            //        {
            //            Id = contactId,
            //            OrderNumber = requisitionId.ToString()
            //        }));
            //    }                
            //}

            ////SEND REQUISITION APPROVAL EMAIL
            //if (status == 2)
            //{
            //    BackgroundJob.Enqueue(() => _notificationService.SendNotification(EventType.RequisitionApproved, new EmailModel() { OrderNumber = Convert.ToString(requisitionId) }));
            //}
            //else if (status == 3) //SEND REQUISITION REJECTED EMAIL
            //{
            //    BackgroundJob.Enqueue(() => _notificationService.SendNotification(EventType.RequisitionRejected, new EmailModel() { OrderNumber = Convert.ToString(requisitionId) }));
            //}

            return Ok(result.IsSuccess);
        }

        [HttpGet]
        [Route("requisitionApprovalDetails")]
        public async Task<IActionResult> GetRequisitionApprovalDetails(int requisitionId, int approvalOfficerId)
        {
            var requisitionResult = await _requisitionService.GetRequisitionApprovalDetails(requisitionId, approvalOfficerId);
            if (!requisitionResult.IsSuccess)
            {
                return BadRequest(requisitionResult.FailureReason);
            }
            return Ok(requisitionResult.Output);
        }

        [HttpGet]
        [Route("unusedReqNoList")]
        public async Task<IActionResult> GetPONumberList(string financialYear, int branchId, string createdBy)
        {
            var poList = await _requisitionService.GetReqNumberList(financialYear, branchId, createdBy);
            return Ok(poList);
        }

        [HttpGet]
        [Route("unusedReqNoListforPopUp")]
        public async Task<IActionResult> GetReqNumberList(string financialYear, int branchId, int userId)
        {
            var poList = await _requisitionService.GetReqNumberListforPopUp(financialYear, branchId, userId);
            return Ok(poList);
        }


        [HttpGet]
        [Route("getRequisitionStatus")]
        public async Task<ActionResult> GetRequisitionStatus(int categoryId, int branchId, string financialYear, string createdBy, int requestType)
        {
            return Ok(await _requisitionService.GetRequisitionStatus(categoryId, branchId, financialYear, createdBy, requestType));
        }

        [HttpGet]
        [Route("checkIfRequisitionExists")]
        public async Task<IActionResult> CheckIfRequisitionExists(int categoryId, int subCategoryId, string createdBy)
        {
            var result = await _mediator.Send(new CheckRequisitionExistsQuery
            {
                CategoryId = categoryId,
                SubCategoryId = subCategoryId,
                CreatedBy = createdBy
            });
            return Ok(new { success = result });
        }

        [HttpPost]
        [Route("UploadIdCardFile")]
        public async Task<IActionResult> UploadIdCardFile([FromForm] UploadModel model, string requisitionNumber, string loginId, string fileName)
        {
            try
            {
                for (var i = 0; i < model.Files.Count(); i++)
                {
                    using (var stream = new MemoryStream())
                    {
                        await model.Files[i].CopyToAsync(stream);

                        var attachments = new List<Attachment>
                            {
                                new Attachment(new MemoryStream(stream.ToArray()),!string.IsNullOrEmpty(fileName) ? fileName : model.FileName)
                            };

                        await _notificationService.SendNotificationForIdCard(
                            Infrastructure.Constants.EventType.EmployeeIdCard,
                            attachments,
                            loginId,
                            requisitionNumber);
                    }
                }



                //Parallel.ForEach(model.Files, async (item) =>
                //{
                //    using (var stream = new MemoryStream())
                //    {
                //        await item.CopyToAsync(stream);

                //        var attachments = new List<Attachment>();

                //        attachments.Add(new Attachment(new MemoryStream(stream.ToArray()), !string.IsNullOrEmpty(fileName) ? fileName : model.FileName));

                //        await _notificationService.SendNotificationForIdCard(Infrastructure.Constants.EventType.EmployeeIdCard, attachments, loginId, requisitionNumber);
                //    }
                //});

            }
            catch (Exception ex)
            {

            }
            return Ok();

        }

        //[HttpPost]
        //[Route("approvedRequisitionPagedList")]
        //public async Task<DataTableResponse> GetApprovedPagedRequisitionList(DataTableRequest request)
        //{
        //    var requisitions = await _requisitionService.GetApprovedPagedRequisitionList(request.Start, request.Length, request.Order[0].Column, request.Order[0].Dir, request.Search.Value);
        //    return new DataTableResponse()
        //    {
        //        draw = requisitions != null ? request.Draw : 0,
        //        recordsTotal = requisitions != null ? requisitions.Select(x => x.TotalRecords).FirstOrDefault() : 0,
        //        recordsFiltered = requisitions != null ? requisitions.Select(x => x.TotalCount).FirstOrDefault() : 0,
        //        data = requisitions?.ToArray(),
        //        error = requisitions != null ? "" : "There was some error while getting data for Requisition page list "
        //    };
        //}

        [HttpPost]
        [Route("updateRequisitionItemDetails")]
        public async Task<IActionResult> UpdateRequisitionItemDetails(List<CreateRequisitionItemModel> itemModel)
        {
            var result = await _requisitionService.UpdateRequisitionItemDetails(itemModel);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        //This code used for update GM q
        [HttpPost]
        [Route("updateGMQuantity")]
        public async Task<IActionResult> UpdateGMQuantity(UpdateRequisitionModel model)
        {
            var result = await _mediator.Send(new UpdateGMQuantityCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }
    }
}
