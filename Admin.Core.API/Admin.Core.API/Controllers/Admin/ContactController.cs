using Admin.Core.Application.Features.Admin.Contact.Commands;
using Admin.Core.Application.Features.Admin.Contact.Queries;
using Admin.Core.Application.Features.Admin.Ledger.Queries;
using Admin.Core.Application.Models.Admin.Contact;
using Admin.Core.Domain.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/contact")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ContactController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("addContact")]
        public async Task<IActionResult> AddContact(CreateContactModel model)
        {
            var result = await _mediator.Send(new CreateContactCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result);
        }

        [HttpPost]
        [Route("updateContact")]
        public async Task<IActionResult> UpdateContact(UpdateContactModel model)
        {
            var result = await _mediator.Send(new UpdateContactCommand { Model = model });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpPost]
        [Route("removeContact")]
        public async Task<IActionResult> RemoveContact(int id)
        {
            var result = await _mediator.Send(new RemoveContactCommand { Id = id });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok();
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetContactById(int id, int candidateId = 0)
        {
            var result = await _mediator.Send(new GetContactByIdQuery { Id = id, CandidateId = candidateId });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetAllContacts(bool includeInActiveRecords = false)
        {
            var result = await _mediator.Send(new GetAllContactQuery { IncludeInActiveRecords = includeInActiveRecords });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }

        [HttpPost]
        [Route("paging")]
        public async Task<IActionResult> GetPagedContactList(Pagination pagination)
        {
            var result = await _mediator.Send(new GetContactPagingQuery { Pagination = pagination });
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(result.Output);
        }
    }
}
