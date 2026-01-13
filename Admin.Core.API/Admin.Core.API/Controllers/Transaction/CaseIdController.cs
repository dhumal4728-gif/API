using Admin.Core.Application.Features.Transaction.CaseId.Commands;
using Admin.Core.Application.Models.Transaction.CaseId;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Admin.Core.Application.Services;
using Admin.Core.Application.Features.Transaction.CaseId.Queries;
using static Admin.Core.Infrastructure.Constants.SqlConstants;
using Admin.Core.Application.Features.Admin.DispatchRequest.Queries;

namespace Admin.Core.API.Controllers.Transaction
{
    [Route("api/caseId")]
    [ApiController]
    public class CaseIdController : ControllerBase
    {               
        private readonly IMediator _mediator;
        private readonly CaseIdService _caseIdService;
        public CaseIdController(IMediator mediator, CaseIdService getGcDetailServices)
        {
            _mediator = mediator;
            _caseIdService = getGcDetailServices;
        }

        //[HttpPost]
        //[Route("addCaseId")]
        //public async Task<IActionResult> AddCaseId(CreateCaseIdModel caseIdModel)
        //{
        //    var result = await _mediator.Send(new CreateCaseIdCommand { Model = caseIdModel });
        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest(result.FailureReason);
        //    }
        //    return Ok();
        //}

        [HttpPost]
        [Route("updateCaseId")]
        public async Task<IActionResult> UpdateCaseId(UpdateCaseIdModel caseIdModel)
        {
            var result = await _mediator.Send(new UpdateCaseIdCommand { Model = caseIdModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }



        [HttpGet]
        [Route("getCaseIdTypeList")]
        public async Task<IActionResult> GetCaseIdTypeList()
        {
            var result = await _caseIdService.GetCaseIdTypeList();
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("getCaseIdStatusList")]
        public async Task<IActionResult> GetCaseIdStatusList()
        {
            var result = await _caseIdService.GetCaseIdStatusList();
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
       
        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetPagedCaseIdList([FromBody] Pagination pagination)
        {
            if (pagination == null)
                return BadRequest("Pagination payload is missing or invalid.");

            var result = await _mediator.Send(new GetCaseIdPagingQuery { Pagination = pagination });

            if (result == null)
                return StatusCode(500, "Internal error: Query handler returned null result.");

            if (!result.IsSuccess)
                return BadRequest(result.FailureReason ?? "Failed to fetch CaseId paging data.");

            if (result.Output == null)
            {
                // Return a safe empty response instead of null
                return Ok(new
                {
                    data = new List<object>(),
                    meta = new { total = 0 }
                });
            }

            return Ok(result.Output);
        }

    }
}