using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.ItemRepository;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Item.Queries
{
    public class GetItemPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }

    public class GetItemPagingHandler : IRequestHandler<GetItemPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IItemRepository _quotationRepository;

        public GetItemPagingHandler(IItemRepository quotationRepository,IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
            _quotationRepository = quotationRepository;
        }

        public async Task<CommandResult> Handle(GetItemPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _quotationRepository.PagingItem(request.Pagination);
                return CommandResult.SuccessWithOutput(data);
            }
            catch (Exception ex)
            {
                 return CommandResult.Fail(ex.Message);
            }
        }
    }
}
