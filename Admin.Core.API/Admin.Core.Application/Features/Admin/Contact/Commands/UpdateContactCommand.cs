using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Contact;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.ContactRepository;
using Admin.Core.Infrastructure.Repositories.Admin;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Application.Features.Admin.Contact.Commands
{
    public class UpdateContactCommand : IRequest<CommandResult>
    {
        public UpdateContactModel Model { get; set; }
    }

    public class UpdateContactHandler : IRequestHandler<UpdateContactCommand, CommandResult>
    {
        private readonly IContactRepository _contactRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public UpdateContactHandler(IContactRepository contactRepository, IMapper mapper, ILog log)
        {
            _contactRepository = contactRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<ContactAggregate>(request.Model);
                await _contactRepository.Update(model);
                //code commented: need to revisit this code for greytip integration
                //var result = await PushUpdatedContactDataToHR(request.Model.Id, request.Model.OldReportingAuthorityId);
                //if (result.IsSuccess)
                //{
                return CommandResult.Success;
                //}
                //else
                //{
                //    return CommandResult.Fail($"Contact data updated, but there was some error updating data to greytip: Error Message: {result.FailureReason}");
                //}
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
