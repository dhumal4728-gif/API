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
    public class GetActualPOReportQuery : IRequest<CommandResult>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string SearchText { get; set; }

    }

    internal class GetActualPOReportHandler : IRequestHandler<GetActualPOReportQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetActualPOReportHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetActualPOReportQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var actualPOReportList = await connection.QueryAsync<dynamic>(SqlConstants.Reporting.SP_GetActualPOReport,
                    new
                    {
                        request.FromDate,
                        request.ToDate,
                        request.SearchText

                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(actualPOReportList);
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
