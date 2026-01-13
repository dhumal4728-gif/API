using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Requisition.Queries;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.RequisitionRepository;
using Admin.Core.Domain.Model.Transaction.BranchExpenseRepository;
using Admin.Core.Infrastructure.Connection;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.BranchExpense.Commands
{

    public class GetBranchExpensePagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }
    internal class GetBranchExpensePagingHandler : IRequestHandler<GetBranchExpensePagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IBranchExpenseRepository _branchExpenseRepository;
        // private readonly ILog _log;

        public GetBranchExpensePagingHandler(IDbConnectionString dbConnectionString, IBranchExpenseRepository branchExpenseRepository)
        {
            _dbConnectionString = dbConnectionString;
            _branchExpenseRepository = branchExpenseRepository;
            //_log = log;
        }

        public async Task<CommandResult> Handle(GetBranchExpensePagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await _branchExpenseRepository.GetPagedBranchExpenseList(request.Pagination.SearchText, request.Pagination.SortDirection,
                                                                     request.Pagination.SortProperty,request.Pagination.AdminRoleId ,request.Pagination.FinancialYear, request.Pagination.LoginBranchId,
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
