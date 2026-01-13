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

namespace Admin.Core.Application.Features.Admin.Reporting.Queries
{
    public class GetItemWisePOReportQuery : IRequest<CommandResult>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string SearchText { get; set; }

    }

    internal class GetItemWisePOReportHandler : IRequestHandler<GetItemWisePOReportQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetItemWisePOReportHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetItemWisePOReportQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var itemwisePOList = await connection.QueryAsync<dynamic>(SqlConstants.Reporting.SP_GetItemwisePOReport, new
                    {
                        request.FromDate,
                        request.ToDate,
                        request.SearchText
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(itemwisePOList);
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
