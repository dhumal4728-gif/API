using Admin.Core.Application.Features.Admin.GodownDetails.Commands;
using Admin.Core.Application.Features.Admin.GodownDetails.Queries;
using Admin.Core.Application.Features.Admin.Ledger.Commands;
using Admin.Core.Application.Models.Admin.GodownDetails;
using Admin.Core.Application.Models.Admin.Ledger;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/godownDetails")]
    [ApiController]
    public class GodownDetailsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IGodownDetailRepository _godownDetailRepository;

        public GodownDetailsController(IMediator mediator, IGodownDetailRepository godownDetailRepository)
        {
            _mediator = mediator;
            _godownDetailRepository = godownDetailRepository;
        }

        [HttpPost]
        [Route("addReplaceGodown")]
        public async Task<IActionResult> AddReplaceGodown(CreateGodownDetailsModel details,string godownTransactionType)
        {
            var result = await _mediator.Send(new CreateGodownDetailsCommand { Model = details, GodownTransactionType = godownTransactionType });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.IsSuccess); 
        }


        [Route("list")]
        [HttpGet]
        public async Task<IActionResult> GetAllGodownDetails()
        {
            var result = await _mediator.Send(new GetAllGodownDetailsQuery { });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("godownRentPendingList")]
        [HttpGet]
        public async Task<IActionResult> GetGodownRentPendingList(string financialYear)
        {
            var result = await _mediator.Send(new GetGodownRentPendingListQuery { FinancialYear= financialYear }); 
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("godownRentPendingListDetails")]
        [HttpGet]
        public async Task<IActionResult> GetGodownRentPendingListDetails(int branchGodownId)
        {
            var result = await _mediator.Send(new GetGodownRentPendingListDetailsQuery { BranchGodownId = branchGodownId }); 
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
         

        [Route("getGodownDetailsList")]
        [HttpGet]
        public async Task<IActionResult> GetGodownDetailsList()
        {
            var result = await _mediator.Send(new GetGodownDetailsListQuery{});
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //[Route("updateGodownDetails")]
        //[HttpPost]
        //public async Task<IActionResult> UpdateGodownDetails(GodownDetailModel model)
        //{
        //    var result = await _godownDetailService.UpdateGodownDetails(model);
        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest(result.FailureReason);
        //    }
        //    return Ok(result.Output);
        //}

        [Route("getGodownReplacementList")]
        [HttpGet]
        public async Task<IActionResult> GetGodownReplacementList()
        {
            var result = await _mediator.Send(new GetGodownReplacementListQuery { });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("getGodownOwnerDetailsList")]
        [HttpGet]
        public async Task<IActionResult> GetGodownOwnerDetailsList(int roleId)
        {
            var result = await _mediator.Send(new GetGodownOwnerDetailsListQuery { RoleId= roleId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("getGodownOwnerDetailsListById")]
        [HttpGet]
        public async Task<IActionResult> GetGodownOwnerDetailsListById(int branchId)
        {
            var result = await _mediator.Send(new GetGodownOwnerDetailByIdQuery { BranchId= branchId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }


        [HttpPost]
        [Route("godownOwnerApprovel")]
        public async Task<IActionResult> GodownOwnerApprovel(CreateGodownDetailsModel model)
        {
            var result = await _mediator.Send(new GodownOwnerApprovelCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [Route("getReplaceGodownBranch")]
        [HttpGet]
        public async Task<IActionResult> GetReplaceGodownBranch()
        {
            var result = await _mediator.Send(new GetReplaceGodownBranchQuery {});
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("getReplaceGodownRoomType")]
        [HttpGet]
        public async Task<IActionResult> GetReplaceGodownRoomType(int branchId)
        {
            var result = await _mediator.Send(new GetReplaceGodownRoomTypeQuery { BranchId= branchId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("getGodownRoomReplacementList")]
        [HttpPost]
        public async Task<IActionResult> GetGodownRoomReplacementList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetGodownRoomReplacementListQuery() { Model= pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("getAddReplacementGodownListById")]
        [HttpGet]
        public async Task<IActionResult> GetAddReplacementGodownListById(int branchId, int godownId)
        {
            var result = await _mediator.Send(new GetAddReplacementGodownListByIdQuery() { BranchId = branchId, GodownId = godownId });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("getAddReplaceGodownAdminApprovale")]
        public async Task<IActionResult> GetAddReplaceGodownAdminApprovale(CreateGodownDetailsModel model)
        {
            var result = await _mediator.Send(new GetAddReplaceGodownAdminApprovalCommand { Model = model});
            
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [Route("getBranchRoomDetailsByType")]
        [HttpGet]
        public async Task<IActionResult> GetBranchRoomDetailsByType(int branchId, int roomTypeId, int godownId)
        {
            var result = await _mediator.Send(new GetBranchRoomDetailsByTypeQuery() { BranchId = branchId, RoomTypeId=roomTypeId, GodownId = godownId });
            
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("paging")]
        [HttpGet]
        public async Task<IActionResult> AddReplaceGoDownPaging(string user, int branchId)
        {
            var result = await _mediator.Send(new AddReplaceGoDownPagingQuery() { User  = user, BranchId = branchId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("godownPaymentPendingList")]
        [HttpGet]
        public async Task<IActionResult> godownPaymentPendingList(string financialYear,string type,string subType)
        {
            var result = await _mediator.Send(new GetGodownRentPaymentPendingListQuery()
            {
                FinancialYear = financialYear,
                Type= type,
                SubType = subType
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("GodownRentPayemntPendingListForAccount")]
        [HttpGet]
        public async Task<IActionResult> GetGodownRentPaymentPendingListForAccount(string financialYear, string type, string subType)
        {
            var result = await _mediator.Send(new GetGodownRentPaymentPendingListForAccount()
            {
                FinancialYear = financialYear,
                Type = type,
                SubType = subType
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }




        [Route("saveGodownRentPaymentDetails")]
        [HttpPost]
        public async Task<IActionResult> SaveGodownRentPaymentDetails(Domain.Model.Admin.GodownDetailRepository.BranchRentPaymentModel model)
        {
           var result =   await _godownDetailRepository.SaveGodownRentPaymentDetails(model);

            return Ok(result);
        }

        [Route("InsertGodownRentPaymentStatus")]
        [HttpPost]
        public async Task<IActionResult> InsertGodownRentPaymentStatus(List<InsertPaymentStatusModel> model)
        {
            var result = await _godownDetailRepository.InsertGodownRentPaymentStatus(model);

            return Ok(result);
        }

        [Route("RentAccountEffectPush")]
        [HttpPost]
        public async Task<IActionResult> RentAccountEffectPush(int RentPaymentStatusId)
        {
            var result = await _godownDetailRepository.RentAccountEffectPush(RentPaymentStatusId);

            return Ok(result);
        }



        [Route("InsertGodownAccountRentPaymentDoneStatus")]
        [HttpPost]
        public async Task<IActionResult> InsertGodownAccountRentPaymentDoneStatus(List<InsertPaymentStatusModel> model)
        {
            var result = await _godownDetailRepository.InsertGodownAccountRentPaymentDoneStatus(model);

            return Ok(result);
        }

        [Route("GetAccountReleaseRentPayment")]
        [HttpGet]

        public async Task<IActionResult> AccountReleaseRentPayment(string financialYear)
        {
            var result = await _godownDetailRepository.GetAccountReleaseRentPayment(financialYear);

            return Ok(result);
        }

        [Route("approveRejectReplaceGodownByGM")]
        [HttpGet]

        public async Task<IActionResult> ApproveReplacementGodown(int godownId)
        {
            var result = await _godownDetailRepository.ApproveReplacementGodown(godownId);

            return Ok(result);
        }

        [Route("GodownReplacementGMApprovalList")]
        [HttpGet]

        public async Task<IActionResult> GodownReplacementGMApprovalList(string loginId)
        {
            var result = await _godownDetailRepository.GodownReplacementGMApprovalList(loginId);

            return Ok(result);
        }


        [Route("GetGodownOwnerMasterData")]
        [HttpGet]

        public async Task<IActionResult> GetGodownOwnerMasterData()
        {
            var result = await _godownDetailRepository.GetGodownOwnerMasterData();

            return Ok(result);
        }

        [Route("GetAdminGodownMasterData")]
        [HttpGet]

        public async Task<IActionResult> GetGodownOwnerMasterData(int godownId)
        {
            var result = await _godownDetailRepository.GetAdminGOdownMaster(godownId);

            return Ok(result);
        }

        [Route("GetNewBranchMultipleOwnerMaster")]
        [HttpGet]

        public async Task<IActionResult> GetNewBranchMultipleOwnerMaster(string owners)
        {
            var result = await _godownDetailRepository.GetNewBranchMultipleOwnerMaster(owners);

            return Ok(result);
        }




        [Route("GetHoldORReleasePaymentStatusList")]
        [HttpGet]
        public async Task<IActionResult> GetHoldORReleasePaymentStatusList(string financialYear, int statusId,int type,string subType)
        {
            var result = await _mediator.Send(new GetHoldORReleasePaymentStatusListQuery()
            {
                FinancialYear = financialYear,
                StatusId = statusId,
                type= type,
                SubType = subType
            });

            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [Route("GetGodownMasterListForEdit")]
        [HttpGet]
        public async Task<IActionResult> GetGodownMasterListForEdit()
        {
            var result = await _godownDetailRepository.GetGodownMasterListForEdit();

            return Ok(result);
        }


    }

}
