using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.VoucherEntry;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Application.Services
{
    public class VoucherEntryService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;
        public VoucherEntryService(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        //Updatge Voucher Entry approval status master and detail
        public async Task<CommandResult> UpdateVoucherEntryApprovalStatus(int financeApprovalId, string financeApprovalDate, int statusId, int voucherEntryId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var voucherEntry = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_VoucherEntryMaster,
                        new { mode = "approvalStatusUpdate", FinanceApprovalId = financeApprovalId, FinanceApprovalDate = financeApprovalDate, StatusId = statusId, VoucherEntryId = voucherEntryId }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(voucherEntry.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetSelectedVoucherEntryDetails(int voucherEntryId)
        {
            var voucherModel = new CreateVoucherEntryModel();
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_VoucherEntryMaster, new
                    {
                        Id = voucherEntryId,
                        mode = "select"
                    }, commandType: CommandType.StoredProcedure);

                    voucherModel = result.ReadFirstOrDefault<CreateVoucherEntryModel>();

                    if (voucherModel != null)
                    {
                        var VoucherEntryDetails = result.Read<CreateVoucherEntryDetailsModel>().ToList();
                        var voucherCostTransactions = result.Read<CreateVoucherCostTransactionModel>().ToList();
                        foreach (var voucherDetail in VoucherEntryDetails)
                        {
                            voucherModel.VoucherEntryDetails = VoucherEntryDetails.Where(x => x.VoucherEntryId == voucherModel.Id).ToList();
                        }

                        foreach (var transaction in voucherModel.VoucherEntryDetails)
                        {
                            transaction.VoucherCostTransaction = voucherCostTransactions.Where(x => x.VoucherDetailId == transaction.Id && x.VoucherEntryId == transaction.VoucherEntryId).ToList();
                        }
                    }
                    return CommandResult.SuccessWithOutput(voucherModel);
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
