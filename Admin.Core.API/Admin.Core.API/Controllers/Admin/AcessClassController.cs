//using Admin.Api.Helpers;
using Admin.Core.Api.Models;
using Admin.Core.Application.Features.Admin.AcessClass;
using Admin.Core.Application.Features.Admin.AcessClass.Commands;
using Admin.Core.Application.Features.Transaction.BillBooking.Commands;
using Admin.Core.Application.Features.Transaction.BillBooking.Queries;
using Admin.Core.Application.Model.Admin;
using Admin.Core.Application.Models.Transaction.BillBooking;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.AccessControl;
using System.Threading.Tasks;
using System.Web;
//using System.Web.Http;

namespace Admin.Core.Api.Controllers.Admin
{
    [Route("api/accessClass")]
    [ApiController]
    public class AcessClassController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IAcessClassService _acessClassService;
        private readonly IAcessClassRepositroy _acessClassRepositroy;
        private readonly ILog _log;
        //public AcessClassController() { }

        public AcessClassController(IAcessClassService acessClassService, IAcessClassRepositroy acessClassRepositroy, IMediator mediator)
        {
            _mediator = mediator;
            _acessClassRepositroy = acessClassRepositroy;
            _acessClassService = acessClassService;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAcessClass(string acessType)
        {
            if (string.IsNullOrEmpty(acessType))
            {
                return BadRequest("Access type must be provided.");
            }

            var result = await Task.Run(() => _acessClassRepositroy.GetAllAsync(acessType));

            //if (!result.IsSuccess)
            //{
            //    return BadRequest(result.FailureReason);
            //}
            return Ok(result);
        }


        [HttpPost]
        [Route("pagedList")]
        public async Task<IActionResult> GetPagedUserBranchAccessList(Pagination pagination, string accessType)
        {

            var result = await _mediator.Send(new UserBranchwiseAccessPagingQuery { Pagination = pagination, AccessType= accessType });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getAcessClass")]
        public async Task<dynamic> GetAcessClassId(int id, string acessType)
        {
            var result = _acessClassRepositroy.Get(id, acessType);

            return Ok(result);
        }


        [HttpPost]
        [Route("addAcessClass")]
        public async Task<IActionResult> AddCategory(AcessClassModel model, string acessType)
        {
            try
            {
                // Sending the request to create access class
                var result = await _mediator.Send(new CreateAccessClassCommand { Model = model, AccessClass = acessType });

                // Check if the result is successful
                if (!result.IsSuccess)
                {
                    // If not successful, return BadRequest with failure reason
                    return BadRequest(new { message = result.FailureReason });
                }

                // Return success response
                return Ok(result.Output);
            }
            catch (SqlException sqlEx)
            {
                // Log the SQL exception and return an error message
                _log.LogException(sqlEx);
                return StatusCode(500, new { message = "Database error occurred: " + sqlEx.Message });
            }
            catch (Exception ex)
            {
                // Log the exception and return a generic error message
                _log.LogException(ex);
                return StatusCode(500, new { message = "An unexpected error occurred. Please try again later." });
            }
        }


        [HttpPost]
        [Route("updateAcessClass")]
        public async Task<IActionResult> UpdateSubGroup(AcessClassModel model, string acessType)
        {
            var result = await _mediator.Send(new UpdateAccessClassCommand { Model = model, AccessClass = acessType });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //[HttpDelete]
        //[Route("removeAcessClass")]
        //public async Task<IActionResult> RemoveSubGroup(int id, string acessType)
        //{
        //    var result = _acessClassService.Remove(id, acessType);
        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest(result.FailureReason);
        //    }
        //    return Ok(result.Output);
        //}

        [HttpPost]
        [Route("addAccessClassWiseDetails")]
        public async Task<IActionResult> AddAccessClassMenu(List<AcessClassModel> model)
        {
            var result = await _mediator.Send(new CreateAccessClassMenuCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("userBranchAccess")]
        public async Task<IActionResult> GetBranchAccessByUser(int userId)
        {
            var result = _acessClassService.GetBranchAccessByUser(userId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }


        //[HttpGet]
        //[Route("branchWiseUserAccess")]
        //public async Task<IActionResult> GetUserAccessByBranch(int branchId)
        //{
        //    var result = await _acessClassService.GetUserAccessByBranch(branchId);
        //    return Ok(result);
        //}

        [HttpGet]
        [Route("getAccessClassDetails")]
        public async Task<IActionResult> GetAccessClassDetails(int id)
        {
            var result = _acessClassRepositroy.GetAccessClassDetails(id);
            return Ok(result);
        }

        [HttpGet]
        [Route("searchedContactList")]
        public async Task<IActionResult> GetSearchedContact(string searchText)
        {
            if (string.IsNullOrEmpty(searchText))
            {
                return BadRequest("user name should be provided");
            }

            var result = await Task.Run(() => _acessClassRepositroy.GetActiveSearched(searchText));

            //if (!result.IsSuccess)
            //{
            //    return BadRequest(result.FailureReason);
            //}
            return Ok(result);
        }

    }
}