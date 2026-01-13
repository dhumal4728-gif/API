using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using Admin.Core.Infrastructure.Connection;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.PurchaseOrder.Queries
{

}
public class GetPurchaseApprovalDetailsQuery : IRequest<CommandResult>
{
    public int purchaseOrderId { get; set; }
    public string mode { get; set; }
}
public class GetPurchaseApprovalDetailsQueryHandler : IRequestHandler<GetPurchaseApprovalDetailsQuery, CommandResult>
{
    private readonly IDbConnectionString _dbConnectionString;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    public GetPurchaseApprovalDetailsQueryHandler(IDbConnectionString dbConnectionString, IPurchaseOrderRepository purchaseOrderRepository)
    {
        _dbConnectionString = dbConnectionString;
        _purchaseOrderRepository = purchaseOrderRepository;
    }

    public async Task<CommandResult> Handle(GetPurchaseApprovalDetailsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                var result = await _purchaseOrderRepository.GetPurchaseApprovalDetailsQuery(request.purchaseOrderId, request.mode);
                return CommandResult.SuccessWithOutput(result);
            }
        }
        catch (Exception ex)
        {
            return CommandResult.Fail(ex.Message);
            throw;
        }
    }
}

