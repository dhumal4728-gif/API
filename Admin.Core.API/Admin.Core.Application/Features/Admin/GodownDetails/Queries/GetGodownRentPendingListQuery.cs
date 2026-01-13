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

namespace Admin.Core.Application.Features.Admin.GodownDetails.Queries
{
    public class GetGodownRentPendingListQuery : IRequest<CommandResult>
    {
        public string FinancialYear { get; set; }
    }

    public class GetGodownRentPendingListHandler : IRequestHandler<GetGodownRentPendingListQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetGodownRentPendingListHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetGodownRentPendingListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownRentPendingList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "godownRentPendingList",
                        FinancialYear = request.FinancialYear
                    }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(godownRentPendingList);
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
