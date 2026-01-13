using Admin.Core.Application.Common.Core;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Model.Admin.ContactRepository;
using Admin.Core.Application.Models.Admin.Contact;
using AutoMapper;
using static Admin.Core.Infrastructure.Constants.SqlConstants;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Admin.Contact.Commands
{
    public class CreateContactCommand : IRequest<CommandResult>
    {
        public CreateContactModel Model { get; set; }
    }

    public class CreateContactHandler : IRequestHandler<CreateContactCommand, CommandResult>
    {
        private readonly IContactRepository _contactRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateContactHandler(IContactRepository contactRepository, IMapper mapper, ILog log)
        {
            _contactRepository = contactRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<ContactAggregate>(request.Model);
                await _contactRepository.Add(model);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
