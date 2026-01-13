using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.BranchStockRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.BranchStock.Queries
{
    public class GetBranchStockPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }

    public class GetBranchStockPagingHandler : IRequestHandler<GetBranchStockPagingQuery, CommandResult>
    {
        private readonly IBranchStockRepository _branchStockRepository;
        private readonly ILog _log;

        public GetBranchStockPagingHandler(IBranchStockRepository branchStockRepository, ILog log)
        {
            _branchStockRepository = branchStockRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBranchStockPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _branchStockRepository.GetPagedBranchStockList(request.Pagination);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
