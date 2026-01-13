using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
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

namespace Admin.Core.Application.Features.Admin.Reporting.Queries
{
    public class GetBranchInwardOutwardReportQuery : IRequest<CommandResult>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string SearchText { get; set; }

    }

    internal class GetBranchInwardOutwardReportHandler : IRequestHandler<GetBranchInwardOutwardReportQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetBranchInwardOutwardReportHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBranchInwardOutwardReportQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                     
                    var inwardOutwardItemList = await connection.QueryAsync<dynamic>(SqlConstants.Reporting.SP_GetBranchInwardOutwardReport, new
                    {
                        request.FromDate,
                        request.ToDate,
                        request.SearchText
                       
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(inwardOutwardItemList);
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
