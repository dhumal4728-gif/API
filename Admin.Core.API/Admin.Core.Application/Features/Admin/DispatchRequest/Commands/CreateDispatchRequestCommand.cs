using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.DispatchRequest;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.DispatchRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.DispatchRequest.Commands
{
    public class CreateDispatchRequestCommand : IRequest<CommandResult>
    {
        public CreateDispatchRequestModel Model { get; set; }
    }

    public class CreateDispatchRequestHandler : IRequestHandler<CreateDispatchRequestCommand, CommandResult>
    {
        private readonly IDispatchRequestRepository _dispatchRequestRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public CreateDispatchRequestHandler(IDispatchRequestRepository dispatchRequestRepository, ILog log, IMapper mapper)
        {
            _dispatchRequestRepository = dispatchRequestRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreateDispatchRequestCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var dispatchModel = _mapper.Map<DispatchRequestAggregate>(request.Model);
                await _dispatchRequestRepository.Add(dispatchModel);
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
