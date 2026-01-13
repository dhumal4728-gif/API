using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.LedgerRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Ledger.Queries
{
    public class GetLedgerByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetLedgerByIdHandler : IRequestHandler<GetLedgerByIdQuery, CommandResult>
    {
        private readonly ILedgerRepository _legderRepository;
        private readonly ILog _log;

        public GetLedgerByIdHandler(ILedgerRepository legderRepository, ILog log)
        {
            _legderRepository = legderRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetLedgerByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var ledger = await _legderRepository.Get(request.Id);
                return CommandResult.SuccessWithOutput(ledger);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
