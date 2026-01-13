using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Ledger.Commands;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using System;
using Admin.Core.Domain.Model.Admin.LedgerRepository;
using System.Data.SqlClient;
using Admin.Core.Infrastructure.Connection;
using AutoMapper;
using Admin.Core.Domain.Logging;
using System.Collections.Generic;

namespace Admin.Core.Application.Features.Admin.Ledger.Queries
{
    public class GetAllLedgerQuery : IRequest<CommandResult>
    {
    }

    public class GetAllLedgerHandler : IRequestHandler<GetAllLedgerQuery, CommandResult>
    {
        private readonly ILedgerRepository _legderRepository;
        private readonly ILog _log;

        public GetAllLedgerHandler(ILedgerRepository legderRepository, ILog log)
        {
            _legderRepository = legderRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAllLedgerQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var ledgers = await _legderRepository.GetAll();
                return CommandResult.SuccessWithOutput(ledgers);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
