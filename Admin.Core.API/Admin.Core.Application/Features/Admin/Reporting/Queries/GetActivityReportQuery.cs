using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Reporting.Queries
{
    internal class GetActivityReportQuery : IRequest<CommandResult>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    internal class GetActivityReportHandler : IRequestHandler<GetActivityReportQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetActivityReportHandler(IDbConnectionString dbConnectionString, IConfiguration configuration, ILog log)
        {
            //_dbConnectionString = dbConnectionString;
            //_configuration = configuration;
            //_log = log;
        }

        public async Task<CommandResult> Handle(GetActivityReportQuery request, CancellationToken cancellationToken)
        {
            //try
            //{
            //    using (var connection = _dbConnectionString.GetConnection())
            //    {
            //        var activityList = await connection.QueryAsync<dynamic>(SqlConstants.Reporting.SP_UserActivityMaster,
            //                            new
            //                            {
            //                                request.FromDate,
            //                                request.ToDate,
            //                                Key = ConfigurationManager.AppSettings["apiKey"],
            //                                mode = "list"
            //                            }, commandType: CommandType.StoredProcedure);
            //        return CommandResult.SuccessWithOutput(activityList);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _log.LogException(ex);
            //    return CommandResult.Fail(ex.Message);
            //}
            return null;
        }
    }
}
