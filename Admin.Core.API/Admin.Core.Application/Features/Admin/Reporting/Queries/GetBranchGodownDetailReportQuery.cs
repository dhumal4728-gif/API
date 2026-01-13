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
    public class GetBranchGodownDetailReportQuery : IRequest<CommandResult>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    internal class GetBranchGodownDetailReportHandler : IRequestHandler<GetBranchGodownDetailReportQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetBranchGodownDetailReportHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBranchGodownDetailReportQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branchGodownDetail = await connection.QueryAsync<dynamic>(SqlConstants.Reporting.SP_BranchGodownDetailReport,
                    new
                    {
                        request.FromDate,
                        request.ToDate
                    }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(branchGodownDetail);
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
