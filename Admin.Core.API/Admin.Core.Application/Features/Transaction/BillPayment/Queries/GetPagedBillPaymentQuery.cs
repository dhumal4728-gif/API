using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Transaction.BillBooking.Queries;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using Admin.Core.Domain.Model.Transaction.BillPaymentRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Repositories.Transaction;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.BillPayment.Queries
{
    public class GetPagedBillPaymentQuery : IRequest<CommandResult>
    {
        public Pagination Pagination { get; set; }
    }
    public class GetBillPaymentPagingHandler : IRequestHandler<GetPagedBillPaymentQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;
        private readonly IBillPaymentRepository _billPaymentRepository;

        public GetBillPaymentPagingHandler(IDbConnectionString dbConnectionString, ILog log, IBillPaymentRepository billPaymentRepository)
        {
            _dbConnectionString = dbConnectionString;
            _billPaymentRepository = billPaymentRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetPagedBillPaymentQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var billPaymentList = await _billPaymentRepository.GetPagedBillPaymentList(request.Pagination.SearchText, request.Pagination.SortDirection,
                                                                   request.Pagination.SortProperty, request.Pagination.FinancialYear,
                                                                   request.Pagination.CurrentPage, request.Pagination.PerPage);
                    return CommandResult.SuccessWithOutput(billPaymentList);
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


