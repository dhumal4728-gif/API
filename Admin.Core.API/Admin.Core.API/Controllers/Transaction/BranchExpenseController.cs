using Admin.Core.Application.Features.Transaction.BranchExpense.Commands;
using Admin.Core.Application.Models.Transaction.BranchExpense;
using Admin.Core.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
//using Admin.Core.API.Helpers;
using System.Collections.Generic;
using Admin.Core.Application.Features.Admin.Requisition.Queries;
using Admin.Core.Domain.Core;

namespace Admin.Core.API.Controllers.Transaction
{
    [Route("api/BranchExpense")]
    [ApiController]
    public class BranchExpenseController: ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly BranchExpenseService _branchExpenseService;
        public BranchExpenseController(IMediator mediator, BranchExpenseService getBranchDetailServices)
        {
            _mediator = mediator;
            _branchExpenseService = getBranchDetailServices;
        }

        [HttpPost]
        [Route("addBranchExpense")]
        public async Task<IActionResult> AddBranchExpense(CreateBranchExpenseModel bCDModel)
        {
            var result = await _mediator.Send(new CreateBranchExpenseCommand { Model = bCDModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("updateBranchExpense")]
        public async Task<IActionResult> UpdateBranchExpense(UpdateBranchExpenseModel branchExpenseModel)
        {
            var result = await _mediator.Send(new UpdateBranchExpenseCommand { Model = branchExpenseModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("getBranchExpenceExcessAmountPendingList")]
        //[DeflateCompression]
        public async Task<IActionResult> GetBranchExpenceExcessAmountPendingList(int adminApprovalId)
        {
            var result = await _branchExpenseService.GetBranchExpenceExcessAmountPendingList(adminApprovalId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }

            return Ok(result);
        }

        [HttpGet]
        [Route("getUserBranchExpenseList")]

        public async Task<IActionResult> GetUserBranchExpenseList(int loginBranchId, string financialYear, int roleId)
        {
            var result = await _branchExpenseService.GetUserBranchExpenseList(loginBranchId, financialYear, roleId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //Not use this API (Charge Head wise budget API)
        [HttpGet]
        [Route("getChargeHeadBudgetList")]
        public async Task<IActionResult> GetChargeHeadBudgetList(int loginBranchId)
        {
            var result = await _branchExpenseService.GetChargeHeadBudgetList(loginBranchId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }


        [HttpGet]
        [Route("getRequisitionNo")]
        //[DeflateCompression]
        public async Task<IActionResult> GetRequisitionNoList(int loginBranchId, int chargeheadId)
        {
            var result = await _branchExpenseService.GetRequisitionNoList(loginBranchId, chargeheadId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getBranchExpenceExcessAmountSelectedList")]
        //[DeflateCompression]
        public async Task<IActionResult> GetBranchExpenceExcessAmountSelectedList(int branchExpenseId, int loginbranchId)
        {
            var result = await _branchExpenseService.GetBranchExpenceExcessAmountSelectedList(branchExpenseId, loginbranchId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //aman
        [HttpPost]
        [Route("updateBranchExpenceStatus")]
        public async Task<IActionResult> UpdateBranchExpenseStatusPending(List<BranchExpenseDetailsModel> branchExpenseModel, string expenseMode = "cash")
        {
            var result = await _branchExpenseService.UpdateBranchExpenseStatusPending(branchExpenseModel, expenseMode);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //show Branch Expense selected data info
        [HttpGet]
        [Route("getBranchExpenseSelectedList")]

        public async Task<IActionResult> GetBranchExpenseSelectedList(int id)
        {
            var result = await _branchExpenseService.GetBranchExpenseSelectedList(id);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getCheckChargeHeadDoubleEntry")]
        //[DeflateCompression]
        public async Task<IActionResult> GetCheckChargeHeadDoubleEntry(int chargeHeadId, int branchId)
        {
            var result = await _branchExpenseService.GetCheckChargeHeadDoubleEntry(chargeHeadId, branchId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("pagination")]
        public async Task<IActionResult> GetBranchExpensePagedList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetBranchExpensePagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
