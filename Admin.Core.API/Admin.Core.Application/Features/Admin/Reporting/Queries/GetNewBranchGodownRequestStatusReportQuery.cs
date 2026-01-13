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
    public class GetNewBranchGodownRequestStatusReportQuery : IRequest<CommandResult>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    internal class GetNewBranchGodownRequestStatusReportHandler : IRequestHandler<GetNewBranchGodownRequestStatusReportQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetNewBranchGodownRequestStatusReportHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetNewBranchGodownRequestStatusReportQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var newBranchGodownRequestStatusList = await connection.QueryAsync<dynamic>(SqlConstants.Reporting.SP_NewBranchGodownRequestStatusReport,
                    new
                    {
                        request.FromDate,
                        request.ToDate
                    }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(newBranchGodownRequestStatusList);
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
