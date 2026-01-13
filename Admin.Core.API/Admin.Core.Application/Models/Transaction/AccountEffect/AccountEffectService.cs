using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Model.Transaction;
using Admin.Core.Application.Models.AccountEffect;
using Admin.Core.Application.Models.Transaction.AccountEffect;
using Admin.Core.Application.Services;
using Admin.Core.Domain.Model.Transaction.AccountEffectRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using Dapper;
using Admin.Core.Domain.Logging;


namespace Infinity.Application.Features.Transaction.AccountEffect
{
    public class AccountEffectService : IAccountEffectService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IAccountEffectRepository _accountEffectRepository;
        private readonly TransactionErrorLogService _transactionErrorLog;
        private readonly WebTransService _webtransService;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public AccountEffectService(IDbConnectionString dbConnectionString, ILog log, IMapper mapper, IAccountEffectRepository accountEffectRepository, WebTransService webtransService,
            TransactionErrorLogService transactionErrorLog)
        {
            _dbConnectionString = dbConnectionString;
            _accountEffectRepository = accountEffectRepository;
            _webtransService = webtransService;
            _transactionErrorLog = transactionErrorLog;
            _mapper = mapper;
            _log = log;
        }

        /// Function used to Add Account Effect

        public async Task<CommandResult> AddAccountEffect(List<AccountEffectModel> accountEffectList)
        {
            try
            {
                var model = _mapper.Map<List<AccountEffectAggregate>>(accountEffectList);
                await _accountEffectRepository.AddAccountEffect(model);
                return CommandResult.Success;
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(accountEffectList, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail(sqlEx.Message);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<dynamic> GetAllTransactionDetails(int transactionId, string documentType)
        {
            try
            {
                var result = await _accountEffectRepository.GetAllTransactionDetails(transactionId, documentType);
                return CommandResult.SuccessWithOutput(_mapper.Map<List<dynamic>>(result));
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(new { transactionId, documentType }, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail(sqlEx.Message);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        /// <summary>
        /// Function used to update webtrans series id in respective tables based on document type
        /// </summary>
        /// <param name="webTransVoucherId"></param>
        /// <param name="documentType"></param>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        public async Task UpdateWebTransSeriesNumber(string documentType, int transactionId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetAdminConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AccountEffectMaster, new { mode = "seriesNumberUpdate", TransactionId = transactionId, DocumentType = documentType }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
        }

        /// <summary>
        /// Function used to update status whether records are pushed to webtrans
        /// </summary>
        /// <param name="branchExpenseId"></param>
        /// <returns></returns>
        public async Task UpdatePushedToWebTransStatus(int transactionId, SqlMode sqlMode, DocumentType documentType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetAdminConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_UpdateTransactionWebTransStatus, new { mode = EnumHelper.GetEnumDescription(sqlMode), transactionId, DocumentType = documentType.GetEnumDescription() }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
        }

        public async Task<CommandResult> PushDataToWebtransAndAccountEffect(int transactionId, SqlMode mode, DocumentType transactionType)
        {
            var transactionErrorModel = new TransactionErrorLog()
            {
                TransactionId = transactionId,
                TransactionType = Convert.ToString(transactionType),
                OperationType = mode
            };

            try
            {

                var result = await GetTransactionDataEntryDetails(transactionId, Convert.ToString(transactionType));
                if (result.IsSuccess)
                {
                    var webTransModel = (WebtransVoucherModel)result.Output;
                    if (webTransModel.Voucher != null && webTransModel.Details.Count > 0)
                    {


                        var transactionDetailsResult = await GetAllTransactionDetails(transactionId, Convert.ToString(transactionType));
                        if (transactionDetailsResult.IsSuccess)
                        {
                            var transactionDetailsModel = transactionDetailsResult.Output;


                           // var accountEffectResult = await AddAccountEffect(transactionDetailsModel);
                            // await UpdateWebTransSeriesNumber(Convert.ToString(transactionType), transactionId);

                            await _transactionErrorLog.SaveTransationLogDetails(transactionErrorModel);
                            // await UpdatePushedToWebTransStatus(transactionId, mode, transactionType);

                            if (mode == SqlMode.Insert && (webTransModel.Voucher.ETransVoucherId == 0))
                            {
                                await AddToEtrans(transactionId, Convert.ToString(mode), Convert.ToString(transactionType));
                            }

                            else if (mode == SqlMode.Update && (webTransModel.Voucher.ETransVoucherId != 0))
                            {
                                await AddToEtrans(transactionId, Convert.ToString(mode), Convert.ToString(transactionType));

                            }
                            else if (webTransModel.Voucher.ETransVoucherId != 0)
                            {
                                await AddToEtrans(transactionId, Convert.ToString(SqlMode.Update), Convert.ToString(transactionType));

                            }

                        }

                    }



                }
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                await _transactionErrorLog.SaveTransationLogDetails(transactionErrorModel);
                return CommandResult.Fail(ex.Message);
            }
           
        }

        /// <summary>
        /// Function used to get all transaction details based on transaction type
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="transactionType"></param>
        /// <returns></returns>
        public async Task<CommandResult> GetTransactionDataEntryDetails(int transactionId, string transactionType)
        {
            var voucherModel = new WebtransVoucherModel();
            try
            {
                var accountType = new[] { "Debit", "Credit" };

                using (var connection = _dbConnectionString.GetConnection())
                {
                    var voucherTransaction = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_GetDataForPushingRecordToWebTrans,
                        new
                        {
                            TransactionId = transactionId,
                            mode = transactionType
                        }, commandType: CommandType.StoredProcedure);

                    voucherModel.Voucher = voucherTransaction.ReadFirstOrDefault<Voucher>();

                    if (voucherModel != null)
                    {
                        var voucherDetails = voucherTransaction.Read<VoucherDetails>().ToList();
                        var voucherCostTransactions = voucherTransaction.Read<VoucherCostTransactions>().ToList();

                        foreach (var voucherDetail in voucherDetails)
                        {
                            voucherModel.Details = voucherDetails.Where(x => x.VoucherEntryId == voucherModel.Voucher.VoucherId).ToList();
                        }

                        foreach (var type in accountType)
                        {
                            var voucherDetailsObject = voucherModel.Details.Where(x => x.Type == type);
                            if (voucherCostTransactions.Where(y => y.Type == type).Any() && voucherCostTransactions.Where(y => y.Type == type).Count() > 0)
                            {
                                voucherDetailsObject.ToList().ForEach(x =>
                                {
                                    //x.CostTransactions = voucherCostTransactions.Where(y => y.VoucherDetailId == x.VoucherDetailsId && y.Type == x.Type).ToList();
                                    if (transactionType == "BillBooking")
                                    {
                                        x.CostTransactions = voucherCostTransactions.Where(y => y.LedgerId == x.LedgerId && y.Type == x.Type).ToList();
                                    }
                                    else
                                        x.CostTransactions = voucherCostTransactions.Where(y => y.VoucherDetailId == x.VoucherDetailsId && y.Type == x.Type).ToList();
                                });
                            }
                        }

                    }
                }
                return CommandResult.SuccessWithOutput(voucherModel);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
        public async Task AddToEtrans(int transactionId, string mode, string transactionType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddToETrans, new { TransactionId = transactionId, TransactionType = transactionType, Mode = mode }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
        }
    }
}
