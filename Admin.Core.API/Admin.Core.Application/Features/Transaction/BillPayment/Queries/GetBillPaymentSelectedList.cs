using Admin.Core.Application.Common.Core;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;
using Dapper;
using System.Linq;
using Admin.Core.Application.Models.Transaction.BranchExpense;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using Admin.Core.Domain.Model.Transaction.BillPaymentRepository;
using Admin.Core.Infrastructure.Repositories.Transaction;

namespace Admin.Core.Application.Features.Transaction.BillPayment.Queries
{
    public class GetBillPaymentSelectedList : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }
    public class GetBillPaymentHandler : IRequestHandler<GetBillPaymentSelectedList, CommandResult>
    {
        private readonly IBillPaymentRepository _billPaymentRepository;
        private readonly ILog _log;
        public GetBillPaymentHandler(IBillPaymentRepository BillPaymentRepository, ILog log)
        {
            _billPaymentRepository = BillPaymentRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBillPaymentSelectedList request, CancellationToken cancellationToken)
        {

            try
            {
                var result = await _billPaymentRepository.GetBillPayment(request.Id);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
            //dynamic billPaymentList = null;
            ////var billPaymentModel = new BillPaymentModel();
            //try
            //{
            //    using (var connection = _dbConnectionString.GetConnection())
            //    {
            //        var billPaymentresult = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BillPaymentMaster,
            //            new
            //            {
            //                mode = "getBillPaymentSelectedList",
            //                Id = request.Id
            //            }, commandType: CommandType.StoredProcedure);
            //        billPaymentList = billPaymentresult.ReadFirstOrDefault<dynamic>();

            //        if (billPaymentList != null)
            //        {
            //            var billPaymentDetails = billPaymentresult.Read<dynamic>().ToList();
            //           // var branchPaymentCostTransactions = billPaymentresult.Read<dynamic>().ToList();

            //           // billPaymentList.BillPaymentDetails = billPaymentDetails;

            //            //foreach (var transaction in billPaymentList.BillPaymentDetails)
            //            //{
            //            //    transaction.BillPaymentCostTransaction = branchPaymentCostTransactions.Where(x => x.BillPaymentId == transaction.BillPaymentId && x.BillPaymentDetailId == transaction.Id).ToList();
            //            //}
            //        }
            //        return CommandResult.SuccessWithOutput(billPaymentList);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _log.LogException(ex);
            //    return CommandResult.Fail(ex.Message);
            //}
        }

    }
}
