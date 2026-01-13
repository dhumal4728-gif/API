using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.PurchaseOrder;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using Admin.Core.Infrastructure.Connection;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.PurchaseOrder.Commands
{
    public class UpdatePurchaseOrderCommand : IRequest<CommandResult>
    {
        public UpdatePurchaseOrderModel Model { get; set; }
    }

    public class UpdatePurchaseOrderHandler : IRequestHandler<UpdatePurchaseOrderCommand, CommandResult>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly ILog _log;
        private readonly IMapper _mapper;

        public UpdatePurchaseOrderHandler(IPurchaseOrderRepository purchaseOrderRepository, ILog log, IMapper mapper)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdatePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<PurchaseOrderAggregate>(request.Model);
                await _purchaseOrderRepository.Update(model);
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
