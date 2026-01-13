using Admin.Core.Application.Features.Admin.Item;
using Admin.Core.Application.Features.Admin.MaterialReplacement;
using Admin.Core.Application.Models.Admin.MaterialReplacement;
using Admin.Core.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/replacement")]
    [ApiController]
    public class MaterialReplacementController : ControllerBase
    {
        private readonly IMediator _mediator;

        private readonly MaterialReplacementService _replacementService;
        public MaterialReplacementController(IMediator mediator, MaterialReplacementService replacementService)
        {
            _mediator = mediator;
            _replacementService = replacementService;
        }

        [HttpGet]
        [Route("replacementList")]
        public async Task<IActionResult> GetMaterialReplacementList(int approvalOfficerId, string adminOfficerId)
        {
            var result = await _replacementService.GetGoodsReplacementList(approvalOfficerId, adminOfficerId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
        [HttpPost]
        [Route("approveRejectRequest")]
        public async Task<IActionResult> ApproveRejectRequest(List<MaterialReplacementModel> model)
        {
            var result = await _replacementService.ApproveRejectReplacementRequest(model);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
