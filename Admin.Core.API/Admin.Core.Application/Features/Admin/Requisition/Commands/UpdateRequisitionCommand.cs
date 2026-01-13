using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Requisition;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.RequisitionRepository;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Requisition.Commands
{
    public class UpdateRequisitionCommand : IRequest<CommandResult>
    {
        public UpdateRequisitionModel Model { get; set; }
    }

    public class UpdateRequisitionHandler : IRequestHandler<UpdateRequisitionCommand, CommandResult>
    {
        private readonly IRequisitionRepository _requisitionRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public UpdateRequisitionHandler(IRequisitionRepository requisitionRepository, IMapper mapper, ILog log)
        {
            _requisitionRepository = requisitionRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateRequisitionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<RequisitionAggregate>(request.Model);
                await _requisitionRepository.UpdateRequisition(result);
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
