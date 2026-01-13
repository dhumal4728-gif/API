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
    public class GetConsumptionReportQuery : IRequest<CommandResult>
    {
        public int Month { get; set; }
        public int ItemId { get; set; }
        public int Year { get; set; }
    }

    internal class GetConsumptionReportHandler : IRequestHandler<GetConsumptionReportQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetConsumptionReportHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetConsumptionReportQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var consumptionReportData = await connection.QueryAsync<dynamic>(SqlConstants.Reporting.SP_GetMonthlyConsumptionReport, new
                    {
                        request.Month,
                        request.ItemId,
                        request.Year
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(consumptionReportData);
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
