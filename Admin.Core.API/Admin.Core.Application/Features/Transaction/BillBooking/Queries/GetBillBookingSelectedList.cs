using Admin.Core.Application.Common.Core;
using Admin.Core.Infrastructure.Constants;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Admin.Core.Infrastructure.Connection;
using Dapper;
using System.Linq;
using System.Threading;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;

namespace Admin.Core.Application.Features.Transaction.BillBooking.Queries
{
    public class GetBillBookingSelectedList : IRequest<CommandResult>

    {
        public int Id { get; set; }
    }

    public class GetBillBookingHandler : IRequestHandler<GetBillBookingSelectedList, CommandResult>
    {
        private readonly IBillBookingRepository _billBookingRepository;
        private readonly ILog _log;
        public GetBillBookingHandler(IBillBookingRepository billBookingRepository, ILog log)
        {
            _billBookingRepository = billBookingRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBillBookingSelectedList request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _billBookingRepository.GetBillBooking(request.Id);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

    }

}
