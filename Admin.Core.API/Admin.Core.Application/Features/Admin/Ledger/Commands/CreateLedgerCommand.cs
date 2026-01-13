using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Ledger;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.LedgerRepository;
using Admin.Core.Infrastructure.Connection;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Ledger.Commands
{
    public class CreateLedgerCommand: IRequest<CommandResult>
    {
        public CreateLedgerModel Model { get; set; }
    }

    public class CreateLedgerHandler : IRequestHandler<CreateLedgerCommand, CommandResult>
    {
        private readonly ILedgerRepository _legderRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateLedgerHandler(ILedgerRepository legderRepository, IMapper mapper, ILog log)
        {
            _legderRepository = legderRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateLedgerCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<LedgerAggregate>(request.Model);
                await _legderRepository.Add(model);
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
