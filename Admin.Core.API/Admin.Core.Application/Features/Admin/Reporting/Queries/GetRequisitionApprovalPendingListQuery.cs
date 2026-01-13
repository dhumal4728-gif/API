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
    public class GetRequisitionApprovalPendingListQuery : IRequest<CommandResult>
    {
    }

    internal class GetRequisitionApprovalPendingListHandler : IRequestHandler<GetRequisitionApprovalPendingListQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetRequisitionApprovalPendingListHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetRequisitionApprovalPendingListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var requisitionPendingList = await connection.QueryAsync<dynamic>(SqlConstants.Requisition.SP_RequisitionMaster, new
                    {
                        mode = "getAdminAssetPendingList"
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(requisitionPendingList);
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
