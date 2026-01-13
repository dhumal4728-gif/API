using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Reporting.Queries
{
    public class GetBranchExpensAllDataReportQuery : IRequest<CommandResult>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int BranchId { get; set; }
        public int RoleId { get; set; }
    }

    internal class GetBranchExpensAllDataReportHandler : IRequestHandler<GetBranchExpensAllDataReportQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetBranchExpensAllDataReportHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBranchExpensAllDataReportQuery request, CancellationToken cancellationToken)
        {
            var allBranchExpenseModel = new List<dynamic>();
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branchExpenseReportList = await connection.QueryMultipleAsync(SqlConstants.Reporting.SP_Transaction_GetBranchExpenseAllDataReport, new
                    {
                        request.FromDate,
                        request.ToDate,
                        request.BranchId,
                        request.RoleId
                    }, commandType: CommandType.StoredProcedure);

                    if (branchExpenseReportList != null)
                    {
                        allBranchExpenseModel = branchExpenseReportList.Read<dynamic>().ToList();
                        var accountEffectCostTransaction = branchExpenseReportList.Read<dynamic>().ToList();

                        foreach (var branchItem in allBranchExpenseModel)
                        {
                            branchItem.CostTransactions = accountEffectCostTransaction.Where(x => x.BranchExpenseId == branchItem.BranchExpenseId).ToList();
                        }
                    }
                    return CommandResult.SuccessWithOutput(allBranchExpenseModel);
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
