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
    public class GetBranchExpenseStatusReportQuery : IRequest<CommandResult>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FinancialYear { get; set; }
    }

    internal class GetBranchExpenseStatusReportHandler : IRequestHandler<GetBranchExpenseStatusReportQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetBranchExpenseStatusReportHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBranchExpenseStatusReportQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var expenseStatusReport = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BranchExpenseMaster,
                    new
                    {
                        mode = "allTransactionReportForStatuswise",
                        request.FinancialYear,
                        request.FromDate,
                        request.ToDate
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(expenseStatusReport);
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
