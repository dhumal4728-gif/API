using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.DispatchRequest.Queries;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.DispatchRepository;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using Admin.Core.Infrastructure.Connection;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.BillBooking.Queries
{
    public class GetBillBookingPagingQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }

    public class GetBillBookingPagingHandler : IRequestHandler<GetBillBookingPagingQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;
        private readonly IBillBookingRepository _billBookingRepository;

        public GetBillBookingPagingHandler(IDbConnectionString dbConnectionString, ILog log, IBillBookingRepository billBookingRepository)
        {
            _dbConnectionString = dbConnectionString;
            _billBookingRepository = billBookingRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBillBookingPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
 
                    var billBookingList = await _billBookingRepository.GetPagedBillBookingList(request.Pagination.SearchText, request.Pagination.SortDirection,
                                                                   request.Pagination.SortProperty, request.Pagination.FinancialYear,
                                                                   request.Pagination.CurrentPage, request.Pagination.PerPage);
                    return CommandResult.SuccessWithOutput(billBookingList);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
            return null;
        }
    }
}
