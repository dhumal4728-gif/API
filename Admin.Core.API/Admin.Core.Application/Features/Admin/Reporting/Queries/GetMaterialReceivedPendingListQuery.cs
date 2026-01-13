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

namespace Admin.Core.Application.Features.Admin.Reporting.Queries
{
    public class GetMaterialReceivedPendingListQuery : IRequest<CommandResult>
    {
        public string FinancialYear { get; set; }
    }

    internal class GetMaterialReceivedPendingListHandler: IRequestHandler<GetMaterialReceivedPendingListQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetMaterialReceivedPendingListHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetMaterialReceivedPendingListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var materialReceivedPendingList = await connection.QueryAsync<dynamic>(SqlConstants.Reporting.SP_GetMaterialReceivedPendingList,
                        new
                        {
                            request.FinancialYear
                        }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(materialReceivedPendingList);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
