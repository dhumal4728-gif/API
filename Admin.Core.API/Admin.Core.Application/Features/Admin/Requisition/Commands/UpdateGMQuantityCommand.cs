using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Requisition.Queries;
using Admin.Core.Application.Models.Admin.Requisition;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using Admin.Core.Domain.Model.Admin.RequisitionRepository;
using Admin.Core.Infrastructure.Common;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Requisition.Commands
{
    public class UpdateGMQuantityCommand : IRequest<CommandResult>
    {
        public UpdateRequisitionModel Model { get; set; }
    }
    public class UpdateGMQuantityHandler : IRequestHandler<UpdateGMQuantityCommand, CommandResult>
    {
        private readonly IRequisitionRepository _requisitionRepository;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        private readonly IExecutionContext _executionContext;

        public UpdateGMQuantityHandler(IRequisitionRepository requisitionRepository, IMediator mediator, IMapper mapper, ILog log, IExecutionContext executionContext)
        {
            _requisitionRepository = requisitionRepository;
            _mediator = mediator;
            _mapper = mapper;
            _log = log;
            _executionContext = executionContext;
        }

        public async Task<CommandResult> Handle(UpdateGMQuantityCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<RequisitionAggregate>(request.Model);
                await _requisitionRepository.UpdateGMQuantity(model);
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
