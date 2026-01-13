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
    public class CreatePurchaseOrderCommand : IRequest<CommandResult>
    {
        public CreatePurchaseOrderModel Model { get; set; }
    }

    public class CreatePurchaseOrderHandler : IRequestHandler<CreatePurchaseOrderCommand, CommandResult>
    {
        private readonly IPurchaseOrderRepository _purchaseorderRepository;
        private readonly ILog _log;
        private readonly IMapper _mapper;

        public CreatePurchaseOrderHandler(IPurchaseOrderRepository purchaseorderRepository, ILog log, IMapper mapper)
        {
            _purchaseorderRepository = purchaseorderRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<PurchaseOrderAggregate>(request.Model);
                var purchaseOrderId = await _purchaseorderRepository.Add(model);
                return CommandResult.SuccessWithOutput(new { purchaseOrderId });
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
