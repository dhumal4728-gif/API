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

namespace Admin.Core.Application.Features.Admin.NewBranch.Commands
{
    public class HoldOrApproveRentBookingCommand : IRequest<CommandResult>
    {
        public int RentId { get; set; }
     
        public string Status { get; set; }
        public string BookedBy { get; set; }
        public string CurrentOrExtra { get; set; }

    }

    public class HoldOrApproveRentBookingCommandHandler : IRequestHandler<HoldOrApproveRentBookingCommand, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public HoldOrApproveRentBookingCommandHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(HoldOrApproveRentBookingCommand request, CancellationToken cancellationToken)
        {
            try
            {   
                using (var connection = _dbConnectionString.GetConnection())
                {
                    connection.Execute(SqlConstants.Godown.SP_InsertGodownRentPaymentStatusMaster, new
                    {
                        mode = "HoldOrApproveRentBooking",
                        RentPaymentStatusId = request.RentId,
                        Status = request.Status,
                        CreatedBy = request.BookedBy,
                        CurrentOrExtra = request.CurrentOrExtra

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
