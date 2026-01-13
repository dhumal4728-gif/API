using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Application.Features.Admin.Reporting.Queries
{
    public class GetIndividualAssetAllocationReportQuery : IRequest<CommandResult>
    {
        public string ItemId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FinancialYear { get; set; }
        public int StatusId { get; set; }
        public string SearchText { get; set; }

    }

    internal class GetIndividualAssetAllocationReportHandler : IRequestHandler<GetIndividualAssetAllocationReportQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetIndividualAssetAllocationReportHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetIndividualAssetAllocationReportQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var individualAssetItemList = await connection.QueryAsync<dynamic>(SqlConstants.Reporting.SP_GetIndividualAssetAllocationReport,
                    new
                    {
                        request.ItemId,
                        request.FromDate,
                        request.ToDate,
                        request.FinancialYear,
                        request.StatusId,
                        request.SearchText
                    }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(individualAssetItemList);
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
