using Admin.Core.Application.Features.Admin.Quotation.Commands;
using Admin.Core.Application.Features.Admin.Quotation.Queries;
using Admin.Core.Application.Models.Admin.Quotation;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/quotation")]
    [ApiController]
    public class QuotationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public QuotationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("{quotationId}")]
        public async Task<IActionResult> GetQuotationById(int quotationId)
        {
            var result = await _mediator.Send(new GetQuotationByIdQuery { Id = quotationId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetQuotations(string financialYear)
        {
            var result = await _mediator.Send(new GetAllQuotationQuery { FinancialYear = financialYear });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("addQuotation")]
        public async Task<IActionResult> AddQuotation(CreateQuotationModel quotationModel)
        {
            var result = await _mediator.Send(new CreateQuotationCommand { Model = quotationModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(new { quotationId = result.Output });
        }

        [HttpPost]
        [Route("updateQuotation")]
        public async Task<IActionResult> UpdateQuotation(UpdateQuotationModel quotationModel)
        {
            var result = await _mediator.Send(new UpdateQuotationCommand { Model = quotationModel });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(new { quotationId = result.Output });

        }

        [HttpPost]
        [Route("removeQuotation")]
        public async Task<IActionResult> RemoveQuotation(int quotationId)
        {
            var result = await _mediator.Send(new RemoveQuotationCommand { Id = quotationId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("pagedList")]
        public async Task<IActionResult> GetPagedQuotationList(Pagination pagination)
        {
            //var quotation = _quotationService.GetPagedQuotationList(request.Start, request.Length, request.Order[0].Column, request.Order[0].Dir, request.Search.Value, financialYear, createdBy);
            //return new  
            //{
            //    draw = quotation != null ? request.Draw : 0,
            //    recordsTotal = quotation != null ? quotation.Select(x => x.TotalRecords).FirstOrDefault() : 0,
            //    recordsFiltered = quotation != null ? quotation.Select(x => x.TotalCount).FirstOrDefault() : 0,
            //    data = quotation?.ToArray(),
            //    error = quotation != null ? "" : "There was some error while getting data for Quotation Master page list "
            //};

            var result = await _mediator.Send(new GetQuotationPagingQuery { Model= pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        //[HttpGet]
        //[Route("unexpiredQuotations")]
        //public async Task<IActionResult> GetUnExpiredQuotations(string financialYear)
        //{
        //    var result = _quotationService.GetUnExpiredQuotations(financialYear);
        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest(result.FailureReason);
        //    }
        //    return Ok(result.Output);
        //}

        //[HttpGet]
        //[Route("lowestQuotationVendors")]
        //public async Task<IActionResult> GetLowestQuotationVendors(string quotationNumber, string financialYear)
        //{
        //    var result = _quotationService.GetLowestQuotationVendors(quotationNumber, financialYear);
        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest(result.FailureReason);
        //    }
        //    return Ok(result.Output);
        //}
    }
}
