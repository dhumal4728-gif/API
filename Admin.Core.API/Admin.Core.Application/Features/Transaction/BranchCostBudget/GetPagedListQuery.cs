using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Transaction.ChargeHead.Query;
using Admin.Core.Domain.Core;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.BranchCostBudget
{
    public class GetBranchCostPagedListQuery : IRequest<CommandResult>
    {
        public MasterPagination Pagination { get; set; }
    }

    public class GetPageListQueryHandler : IRequestHandler<GetBranchCostPagedListQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;

        public GetPageListQueryHandler(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task<CommandResult> Handle(GetBranchCostPagedListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BranchCostBudgetList, new
                    {

                        DisplayStart = request.Pagination.DisplayStart,
                        DisplayLength = request.Pagination.DisplayLength,
                        Search = request.Pagination.Search,
                        SortDir = request.Pagination.SortDir,
                        SortCol = request.Pagination.SortCol
                        // SortCol = "id"

                        //mode = nameof(SqlMode.Paging),
                        //PageNumber = request.Pagination.PageNumber,
                        //RowsPerPage = request.Pagination.RowsPerPage,
                        //SearchText = request.Pagination.SearchText,
                        //SortDirection = request.Pagination.SortDirection,
                        //SortProperty = request.Pagination.SortProperty
                    }, commandType: CommandType.StoredProcedure);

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
