using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Ledger.Queries
{
    public class GetLedgerBySearchTermQuery : IRequest<CommandResult>
    {
        public string SearchTerm { get; set; }
    }

    public class GetLedgerBySearchTermHandler : IRequestHandler<GetLedgerBySearchTermQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetLedgerBySearchTermHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetLedgerBySearchTermQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var ledgerList = await connection.QueryAsync(SqlConstants.Legder.SP_LedgerMaster,
                        new
                        {
                            mode = "getLedgerBySearchTerm",
                            SearchText = request.SearchTerm
                        }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(ledgerList);
                }
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
