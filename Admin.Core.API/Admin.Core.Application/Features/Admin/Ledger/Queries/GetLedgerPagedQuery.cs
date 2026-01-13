using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Ledger.Commands;
using Admin.Core.Application.Models.Admin.Ledger;
using Admin.Core.Domain.Core;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using System;
using Admin.Core.Infrastructure.Constants;
using System.Data;
using Admin.Core.Infrastructure.Connection;
using Dapper;

namespace Admin.Core.Application.Features.Admin.Ledger.Queries
{
    public class GetLedgerPagedQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }

    public class GetLedgerPagedHandler : IRequestHandler<GetLedgerPagedQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;

        public GetLedgerPagedHandler(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task<CommandResult> Handle(GetLedgerPagedQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Legder.SP_LedgerMaster, new
                    {
                        mode = nameof(SqlMode.Paging),
                        DisplayStart = 0,
                        DisplayLength = 10,
                        Search = "",
                        SortDir = "asc",
                        SortCol = 1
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
