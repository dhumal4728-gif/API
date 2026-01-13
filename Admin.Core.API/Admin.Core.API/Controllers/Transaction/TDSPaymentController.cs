//using Admin.Core.Api.Models;
using Admin.Core.Application.Features.Transaction.BillPayment;
using Admin.Core.Application.Features.Transaction.TDSPayment;
using Admin.Core.Application.Model.Transaction;
using Admin.Core.Application.Models.Transaction.TDSPayment;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
//using System.Web.Http;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Api.Controllers.Transaction
{
    [Route("api/tdsPayment")]
    [ApiController]

    public class TDSPaymentController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ITDSPaymentService _tdsPaymentService;

       // public TDSPaymentController() { }

             public TDSPaymentController(IMediator mediator, ITDSPaymentService tdsPaymentService)
        {
            _mediator = mediator;
            _tdsPaymentService = tdsPaymentService;
        }

        

        [HttpGet]
        [Route("getTDSPaymentDetails")]
        public async Task<IActionResult> GetTDSPaymentDetails(string billBookingNo)
        {
            var result = await _tdsPaymentService.GetTDSPaymentDetails(billBookingNo);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }




        [HttpPost]
        [Route("addTDSPayment")]
        public async Task<IActionResult> AddTDSPayment(TDSPaymentModel tdsPaymentModel)
        {
            var result = await _tdsPaymentService.AddTDSPayment(tdsPaymentModel);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        //show TDS Payment selected data info
        //[HttpGet]
        //[Route("getTDSPaymentSelectedList")]
        //public async Task<IHttpActionResult> GetTDSPaymentSelectedList(int tdsId)
        //{
        //    var result = await _tdsPaymentService.GetTDSPaymentSelectedList(tdsId);
        //    if (!result.IsSuccess)
        //    {
        //        return BadRequest(result.FailureReason);
        //    }
        //    return Ok(result.Output);
        //}

        [HttpPost]
        [Route("pagedList")]
        public async Task<IActionResult> GetPagedTDSPaymentList(Pagination pagination)
        {
            var tdsPayment = await _tdsPaymentService.GetPageTDSPaymentDetailsList(pagination.CurrentPage, pagination.PerPage, pagination.SearchText);
            return Ok(tdsPayment);
        }
    }
}
