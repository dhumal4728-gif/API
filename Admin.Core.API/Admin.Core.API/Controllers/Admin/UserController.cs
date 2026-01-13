using Admin.Core.Application.Features.Admin.User.Commands;
using Admin.Core.Application.Features.Admin.User.Queries;
using Admin.Core.Application.Models.Admin.User;
using Admin.Core.Application.Services;
using Admin.Core.Domain.Core; 
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic; 
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/user")]
    [ApiController]
    [Authorize] 
   
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly IMediator _mediator;

        public UserController(UserService userService, IMediator mediator)
        {
            _userService = userService;
            _mediator = mediator;
        }

        [HttpGet]
        [Route("userBranchAccess")]
        public async Task<IActionResult> GetBranchAccessByUser(int userId)
        {
            var result = await _userService.GetBranchAccessByUser(userId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("branchWiseUserAccess")]
        public async Task<IActionResult> GetUserAccessByBranch(int branchId)
        {
            var result = await _userService.GetUserAccessByBranch(branchId);
            return Ok(result);
        }

        [HttpPost]
        [Route("validateUser")]
        public async Task<IActionResult> CheckUserCredentials(string userName, string password, bool isSingleSignOn = false)
        {
            var user = await _userService.CheckUserLogin(userName, password, isSingleSignOn);
            if (!user.IsSuccess)
            {
                return BadRequest(user.FailureReason);
            }
            return user.Output != null ? Ok(user.Output) : Ok(new { loginError = "Invalid UserName Or Password" });
        }

        [HttpGet]
        [Route("securityQuestion")]
        public async Task<IActionResult> GetSecurityQuestion(string loginId, string dateOfBirth)
        {
            var user = await _userService.GetUserSecurityQuestion(loginId, dateOfBirth);
            if (!user.IsSuccess)
            {
                return BadRequest(user.FailureReason);
            }
            return Ok(user.Output);
        }

        [HttpPost]
        [Route("resetPassword")]
        public async Task<IActionResult> ResetUserPassword(string loginId, string dateOfBirth, int securityQuestionId, string securityAnswer, string password)
        {
            var user = await _userService.ResetPassword(loginId, dateOfBirth, securityQuestionId, securityAnswer, password);
            if (!user.IsSuccess)
            {
                return BadRequest(user.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("menuList")]
        public async Task<IActionResult> GetMenuListByLoginId(string loginId, string appType)
        {
            var result = await _userService.GetMenuListByLoginId(loginId, appType);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("saveUserActivity")]
        public async Task<IActionResult> SaveUserActivity(List<UserActivityModel> model)
        {
            var result = await _userService.SaveUserActivity(model);
            if (!result.IsSuccess)
            {
                return BadRequest();
            }
            return Ok();
        }

        [HttpPost]
        [Route("assignBranchToUser")]
        public async Task<IActionResult> AssignBranchToUser(CreateAssignBranchUserModel model)
        {
            var result = await _mediator.Send(new CreateUserBranchAssignCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPut]
        [Route("updateBranchToUser")]
        public async Task<IActionResult> UpdateBranchToUser(UpdateAssignBranchUserModel model)
        {
            var result = await _mediator.Send(new UpdateUserBranchAssignCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpDelete]
        [Route("removeBranchToUser/{id}")]
        public async Task<IActionResult> RemoveBranchToUser(int id)
        {
            var result = await _mediator.Send(new RemoveUserBranchAssignCommand { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetBranchToUserById(int id)
        {
            var result = await _mediator.Send(new GetUserBranchAssignByIdQuery { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetAllBranchToUser()
        {
            var result = await _mediator.Send(new GetAllUserBranchAssignQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetBranchAssignUserPaging(Pagination pagination)
        {
            var result = await _mediator.Send(new GetUserBranchAssignPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }


        [HttpGet]
        [Route("rolewiseMenu")]
        public async Task<IActionResult> GetRoleWiseMenuDetails(bool isForAdmin, bool isForHR, bool isForDVR)
        {
            var result = await _userService.GetRoleWiseMenuDetails(isForAdmin, isForHR, isForDVR);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("GeneratePdf")]
        public async Task<IActionResult> GeneratePdf()
        {
            byte[] result = _userService.GeneratePdf();
            if (result != null)
            {
                return File(result, "application/pdf", $"bank.pdf");

            }
            return Ok();
        }

        [HttpGet]
        [Route("CreateTicketAsync")]
        public async Task<IActionResult> CreateTicketAsync()
        {
            var result = _userService.CreateTicketAsync();
            
            return Ok();
        }

        //[HttpPost]
        //[Route("RentClosure")]
        //public async Task<IActionResult> RentClosure(List<PaymentClosure> paymentClosure)
        //{
        //    var result = await _userService.PaymentClosure(paymentClosure);

        //    return Ok(new {status= 200});
        //}

        [HttpGet]
        [Route("rentcloselist")]
        public async Task<IActionResult> rentcloselist()
        {
            var result = await _userService.RentClosureList();

            return Ok(result);
        }

      
    }
}
