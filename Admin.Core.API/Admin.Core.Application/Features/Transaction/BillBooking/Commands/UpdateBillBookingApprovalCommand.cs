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

namespace Admin.Core.Application.Features.Transaction.BillBooking.Commands
{
    public class UpdateBillBookingApprovalCommand : IRequest<CommandResult>
    {
        public int ReportingApprovalId { get; set; }
        public string ReportingApprovalDate { get; set; }
        public int FinanceApprovalId { get; set; }
        public string FinanceApprovalDate { get; set; }
        public int StatusId { get; set; }
        public int BillBookingId { get; set; }
    }

    public class UpdateBillBookingApprovalHandler : IRequestHandler<UpdateBillBookingApprovalCommand, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public UpdateBillBookingApprovalHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(UpdateBillBookingApprovalCommand request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var billBooking = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BillBookingMaster,
                    new
                    {
                        mode = "approvalStatusUpdate",
                        request.ReportingApprovalId,
                        request.ReportingApprovalDate,
                        request.FinanceApprovalId,
                        request.FinanceApprovalDate,
                        request.StatusId,
                        request.BillBookingId
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(billBooking.ToList());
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
