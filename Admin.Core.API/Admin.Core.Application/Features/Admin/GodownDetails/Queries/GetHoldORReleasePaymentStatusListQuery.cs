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
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.GodownDetails.Queries
{
    public class GetHoldORReleasePaymentStatusListQuery : IRequest<CommandResult>
    {
        public string FinancialYear { get; set; }
        public int StatusId { get; set; }
        public int type { get; set; }
        public string SubType { get; set; }

    }

    public class GetHoldORReleasePaymentStatusListQueryHandler : IRequestHandler<GetHoldORReleasePaymentStatusListQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetHoldORReleasePaymentStatusListQueryHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetHoldORReleasePaymentStatusListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownHoldOrReleasePaymentMaster, new
                    {
                        rentMonth = request.StatusId,
                        financialyear = request.FinancialYear,
                        type = request.type,
                        subType = request.SubType

                    }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(godownDetailsList);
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
