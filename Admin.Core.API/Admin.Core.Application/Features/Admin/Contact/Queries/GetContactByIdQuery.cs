using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.ContactRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Contact.Queries
{
    public class GetContactByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
        public int CandidateId { get; set; } = 0;
    }

    public class GetContacByIdHandler : IRequestHandler<GetContactByIdQuery, CommandResult>
    {
        private readonly IContactRepository _contactRepository;
        private readonly ILog _log;

        public GetContacByIdHandler(IContactRepository contactRepository, ILog log)
        {
            _contactRepository = contactRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetContactByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userContact = await _contactRepository.Get(request.Id, request.CandidateId);
                return CommandResult.SuccessWithOutput(userContact);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
