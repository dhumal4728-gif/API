using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Ledger;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.LedgerRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Ledger.Commands
{
    public class RemoveLedgerCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveLedgerHandler : IRequestHandler<RemoveLedgerCommand, CommandResult>
    {
        private readonly ILedgerRepository _legderRepository;
        private readonly ILog _log;

        public RemoveLedgerHandler(ILedgerRepository legderRepository, ILog log)
        {
            _legderRepository = legderRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(RemoveLedgerCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _legderRepository.Delete(request.Id);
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
