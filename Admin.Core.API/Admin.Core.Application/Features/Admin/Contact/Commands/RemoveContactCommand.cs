using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.ContactRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Contact.Commands
{
    public class RemoveContactCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveContactHandler : IRequestHandler<RemoveContactCommand, CommandResult>
    {
        private readonly IContactRepository _contactRepository;
        private readonly ILog _log;

        public RemoveContactHandler(IContactRepository contactRepository, ILog log)
        {
            _contactRepository = contactRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(RemoveContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _contactRepository.Delete(request.Id);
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
