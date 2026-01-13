using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.ContactRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Contact.Queries
{
    public class GetAllContactQuery: IRequest<CommandResult>
    {
        public bool IncludeInActiveRecords { get; set; } = false;
    }

    public class GetAllContactHandler: IRequestHandler<GetAllContactQuery, CommandResult>
    {
        private readonly IContactRepository _contactRepository;
        private readonly ILog _log;

        public GetAllContactHandler(IContactRepository contactRepository, ILog log)
        {
            _contactRepository = contactRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAllContactQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var contacts = await _contactRepository.GetAll(request.IncludeInActiveRecords);
                return CommandResult.SuccessWithOutput(contacts);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
