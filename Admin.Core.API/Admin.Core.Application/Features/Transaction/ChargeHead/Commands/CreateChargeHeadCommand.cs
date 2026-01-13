using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Transaction.ChargeHead.Commands;
using Admin.Core.Application.Models.Transaction.ChargeHead;
using Admin.Core.Domain.Model.Transaction.ChargeHeadRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Transaction.ChargeHead.Commands
{
    public class CreateChargeHeadCommand : IRequest<CommandResult>
    {
        public CreateChargeHeadModel Model { get; set; }
    }

    public class CreateChargeHeadHandler : IRequestHandler<CreateChargeHeadCommand, CommandResult>
    {
        private readonly IChargeHeadRepository _chargeHeadRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public CreateChargeHeadHandler(IChargeHeadRepository chargeHeadRepository, IMapper mapper, ILog log)
        {
            _chargeHeadRepository = chargeHeadRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateChargeHeadCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<ChargeHeadAggregate>(request.Model);
                await _chargeHeadRepository.AddChargeHead(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
