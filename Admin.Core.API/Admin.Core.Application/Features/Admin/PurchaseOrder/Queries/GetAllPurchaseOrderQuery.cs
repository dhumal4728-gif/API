using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.PurchaseOrder.Queries
{
    public class GetAllPurchaseOrderQuery : IRequest<CommandResult>
    {
        public string FinancialYear { get; set; }
    }

    public class GetAllPurchaseOrderHandler : IRequestHandler<GetAllPurchaseOrderQuery, CommandResult>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly ILog _log;

        public GetAllPurchaseOrderHandler(IPurchaseOrderRepository purchaseOrderRepository, ILog log)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAllPurchaseOrderQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var purchaseorders = await _purchaseOrderRepository.GetAll(request.FinancialYear);
                return CommandResult.SuccessWithOutput(purchaseorders);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
