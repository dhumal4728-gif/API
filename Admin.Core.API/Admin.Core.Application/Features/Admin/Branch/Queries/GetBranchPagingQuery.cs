using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.BranchRepository;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Admin.Core.Infrastructure.Repositories.Admin;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Branch.Queries
{
    public class GetBranchPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }

    public class GetBranchPagingHandler : IRequestHandler<GetBranchPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IBranchRepository _branchRepository;
        public GetBranchPagingHandler(IBranchRepository branchRepository,IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
            _branchRepository = branchRepository;
        }

        public async Task<CommandResult> Handle(GetBranchPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _branchRepository.PagingBranch(request.Pagination);
                return CommandResult.SuccessWithOutput(data);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
                throw;
            }
        }
    }
}
