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
    public class GetGodownRentPaymentPendingListQuery : IRequest<CommandResult>
    {
        public string FinancialYear { get; set; }
        public int StatusId { get; set; }

        public string Type { get; set; }
        public string SubType { get; set; }

    }

    public class GetGodownRentPaymentPendingListQueryHandler : IRequestHandler<GetGodownRentPaymentPendingListQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetGodownRentPaymentPendingListQueryHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetGodownRentPaymentPendingListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    
                        var godownRentPendingList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = request.Type == "Rent" ? "godownRentPaymentPendingList" : request.Type == "Approved" ? "Approved"  : "godownDepositPaymentPendingList",
                       
                        FinancialYear = request.FinancialYear,
                        StatusId = request.StatusId,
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
