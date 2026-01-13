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

namespace Admin.Core.Application.Features.Admin.BranchPhysicalStock.Queries
{
    public class CheckEntryExistsForBranchPhysicalStockQuery : IRequest<CommandResult>
    {
        public int BranchId { get; set; }
        public string FinancialYear { get; set; }
    }

    public class CheckEntryExistsForBranchPhysicalStockHandler : IRequestHandler<CheckEntryExistsForBranchPhysicalStockQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public CheckEntryExistsForBranchPhysicalStockHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(CheckEntryExistsForBranchPhysicalStockQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Branch.SP_BranchPhysicalStockMaster, new
                    {
                        mode = "checkEntryExists",
                        BranchId = request.BranchId,
                        FinancialYear = request.FinancialYear
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.Success;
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
