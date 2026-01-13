using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Branch.Queries;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Core;
using Dapper;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using Admin.Core.Infrastructure.Repositories.Admin;
using System.Dynamic;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Application.Features.Admin.PurchaseOrder.Queries
{
    public class GetPurchaseOrderPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }
    public class GetPurchaseOrderPagingHandler : IRequestHandler<GetPurchaseOrderPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public GetPurchaseOrderPagingHandler(IDbConnectionString dbConnectionString, IPurchaseOrderRepository purchaseOrderRepository)
        {
            _dbConnectionString = dbConnectionString;
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<CommandResult> Handle(GetPurchaseOrderPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await _purchaseOrderRepository.GetPagedPurchaseOrderList(request.Pagination.SearchText, request.Pagination.SortDirection,
                                                                     request.Pagination.SortProperty, request.Pagination.FinancialYear, request.Pagination.CreatedBy,
                                                                     request.Pagination.CurrentPage, request.Pagination.PerPage);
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
