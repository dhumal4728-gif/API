using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using Admin.Core.Infrastructure.Connection;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.PurchaseOrder.Queries
{
    public class GetPurchaseOrderNumberQuery: IRequest<CommandResult>
    {
        public string createdBy { get; set; }
    }
    public class GetPurchaseOrderNumberQueryHandler : IRequestHandler<GetPurchaseOrderNumberQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public GetPurchaseOrderNumberQueryHandler(IDbConnectionString dbConnectionString, IPurchaseOrderRepository purchaseOrderRepository)
        {
            _dbConnectionString = dbConnectionString;
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<CommandResult> Handle(GetPurchaseOrderNumberQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await _purchaseOrderRepository.GetPurchaseOrderNumber(request.createdBy);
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
}
