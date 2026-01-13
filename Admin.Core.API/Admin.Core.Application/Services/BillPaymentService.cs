using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using System.Threading.Tasks;
using Admin.Core.Application.Common.Core;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using System.Dynamic;
using System.Linq;
using AutoMapper;
using Admin.Core.Domain.Logging;
using static Admin.Core.Application.Services.EmailService;
using Admin.Core.Application.Services;
using System.Net.Mail;
using Admin.Core.Domain.Model.Transaction.BillPaymentRepository;
using System.IO;
using System.Data;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Application.Models.Transaction.BranchExpense;

namespace Admin.Core.Application.Services
{
    public class BillPaymentService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public BillPaymentService(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> GetBillPaymentVendorList()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BillPaymentMaster, new
                    {
                        mode = "getBillPaymentVendorList",
                        //FinancialYear = financialYear
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(result);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        /// Function used to Get Bill Payment Booking No List
        public async Task<CommandResult> GetBillPaymentBookingNoList(string vendorId, string financialYear)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BillPaymentMaster, new { mode = "getBillPaymentBookingNoList", VendorId = vendorId, FinancialYear = financialYear }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(result);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        //Function used to get vendor against PO no and Advance 
        public async Task<CommandResult> GetAdvancePONumberList(int vendorId, string financialYear)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BillPaymentMaster, new { mode = "getAdvancePONumber", VendorId = vendorId, FinancialYear = financialYear }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(result);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
        //Function used to get vendor against Bill Booking no in On account against
        public async Task<CommandResult> GetOnAccountBillBookingNoList(int vendorId, string financialYear)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BillPaymentMaster, new { mode = "getOnAccountBillBookingNo", VendorId = vendorId, FinancialYear = financialYear }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(result);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetBranchBillBookingList()
        {
            var branchExpenseViewModel = new List<BranchExpenseViewModel>();
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BillPaymentMaster,
                        new
                        {
                            mode = "getBranchBillBookingList",
                        }, commandType: CommandType.StoredProcedure);

                    branchExpenseViewModel = result.Read<BranchExpenseViewModel>().ToList();

                    if (branchExpenseViewModel != null)
                    {
                        var branchExpensePublic = result.Read<BranchExpenseCostTransactionViewModel>().ToList();
                        foreach (var branchExpenseDetail in branchExpenseViewModel)
                        {
                            branchExpenseDetail.BranchExpenseCostTransactionPublic = branchExpensePublic.Where(x => x.BranchExpenseId == branchExpenseDetail.BranchExpenseId).ToList();
                        }
                    }
                    return CommandResult.SuccessWithOutput(branchExpenseViewModel);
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
