using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Branch.Queries;
using Admin.Core.Domain.Model.Admin.BranchRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using Admin.Core.Infrastructure.Repositories.Admin;

namespace Admin.Core.Application.Features.Admin.PurchaseOrder.Queries
{
    public class GetPurchaseOrderByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }
    public class GetPurchaseOrderByIdHandler : IRequestHandler<GetPurchaseOrderByIdQuery, CommandResult>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;

        public GetPurchaseOrderByIdHandler(IPurchaseOrderRepository purchaseOrderRepository)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<CommandResult> Handle(GetPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _purchaseOrderRepository.Get(request.Id);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
