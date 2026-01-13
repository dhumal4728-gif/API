using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.LedgerRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.BillBooking.Queries
{
    public class GetAllBillBookingQuery : IRequest<CommandResult>
    {
    }

    public class GetAllBillBookingHandler : IRequestHandler<GetAllBillBookingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetAllBillBookingHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetAllBillBookingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var vendorDetail = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BillBookingMaster,
                    new { mode = "getBillBookingVendor" }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(vendorDetail.ToList());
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
