using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Transaction.Reason.Commands;
using Admin.Core.Domain.Model.Transaction.ReasonRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;
using Admin.Core.Application.Models.Transaction.Reason;

namespace Admin.Core.Application.Features.Transaction.Reason.Commands
{
    public class CreateReasonCommand : IRequest<CommandResult>
    {
        public CreateReasonModel Model { get; set; }
    }
    public class CreateReasonHandler : IRequestHandler<CreateReasonCommand, CommandResult>
    {
        private readonly IReasonRepository _reasonRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        public CreateReasonHandler(IReasonRepository reasonRepository, IMapper mapper, ILog log)
        {
            _reasonRepository = reasonRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateReasonCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<ReasonAggregate>(request.Model);
                await _reasonRepository.AddReason(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
