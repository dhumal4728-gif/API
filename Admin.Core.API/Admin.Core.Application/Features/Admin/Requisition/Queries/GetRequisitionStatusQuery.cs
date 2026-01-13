using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Requisition.Queries
{
    public class GetRequisitionStatusQuery : IRequest<CommandResult>
    {
        public int CategoryId { get; set; }
        public int BranchId { get; set; }
        public string FinancialYear { get; set; }
        public string CreatedBy { get; set; }
        public int RequestType { get; set; }
    }

    public class GetRequisitionStatusHandler : IRequestHandler<GetRequisitionStatusQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetRequisitionStatusHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetRequisitionStatusQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<string>(SqlConstants.Requisition.SP_GetRequisitionStatus,
                    new
                    {
                        request.CategoryId,
                        request.BranchId,
                        request.FinancialYear,
                        request.CreatedBy,
                        request.RequestType
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(result.FirstOrDefault());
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
