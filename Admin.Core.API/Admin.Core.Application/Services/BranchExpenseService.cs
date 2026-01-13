using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.AccountEffect;
using Admin.Core.Application.Models.Transaction.BranchExpense;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.AccountEffectRepository;
using Admin.Core.Domain.Model.Transaction.BranchExpenseRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Services
{
    public class BranchExpenseService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IAccountEffectService _IaccountEffectService;
        private readonly ILog _log;
        public BranchExpenseService(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> GetBranchExpenceExcessAmountPendingList(int adminApprovalId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var pendingList = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BranchExpenseMaster,
                    new { mode = "pendingList", AdminApprovalId = adminApprovalId }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(pendingList.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<dynamic> GetUserBranchExpenseList(int loginBranchId, string financialYear, int roleId)
        {
            dynamic branchExpenseModel = new List<ExpandoObject>();
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BranchExpenseMaster,
                        new
                        {
                            mode = "userList",
                            LoginBranchId = loginBranchId,
                            FinancialYear = financialYear,
                            RoleId = roleId
                        }, commandType: CommandType.StoredProcedure);

                    branchExpenseModel = result.Read<dynamic>().ToList();

                    if (branchExpenseModel != null)
                    {
                        var branchExpenseDetails = result.Read<dynamic>().ToList();
                        foreach (var brachExpenseDetail in branchExpenseModel)
                        {
                            brachExpenseDetail.BranchExpenseDetails = branchExpenseDetails.Where(x => x.BranchExpenseId == brachExpenseDetail.Id).ToList();
                        }
                    }
                    return CommandResult.SuccessWithOutput(branchExpenseModel);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetChargeHeadBudgetList(int loginBranchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var userList = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BranchExpenseMaster,
                    new { mode = "chargeHeadBudgetList", LoginBranchId = loginBranchId }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(userList.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetRequisitionNoList(int loginBranchId, int chargeheadId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var userList = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BranchExpenseMaster,
                    new { mode = "getRequisitionNo", LoginBranchId = loginBranchId, ChargeheadId = chargeheadId }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(userList.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetBranchExpenceExcessAmountSelectedList(int branchExpenseId, int loginbranchId)
        {
            dynamic branchExpenceList = null;
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branchExpenceresult = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BranchExpenseMaster, new { mode = "approvalList", BranchExpenseId = branchExpenseId, LoginBranchId = loginbranchId }, commandType: CommandType.StoredProcedure);
                    branchExpenceList = branchExpenceresult.ReadFirstOrDefault<dynamic>();
                    if (branchExpenceList != null)
                    {
                        branchExpenceList.BranchExpenseDetails = branchExpenceresult.Read<dynamic>().ToList();
                    }
                    return CommandResult.SuccessWithOutput(branchExpenceList);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> UpdateBranchExpenseStatusPending(List<BranchExpenseDetailsModel> branchExpenseModel, string expenseMode)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    foreach (var expenseItem in branchExpenseModel)
                    {
                        var branchExpenseParam = new DynamicParameters();
                        branchExpenseParam.Add("mode", "statusUpdate");
                        branchExpenseParam.Add("AdminApprovalEmpCode", expenseItem.AdminApprovalName);
                        branchExpenseParam.Add("AdminApprovalId", expenseItem.AdminApprovalId);
                        branchExpenseParam.Add("StatusId", expenseItem.StatusId);
                        branchExpenseParam.Add("Remark", expenseItem.Remark);
                        branchExpenseParam.Add("BranchExpenseId", expenseItem.BranchExpenseId);
                        branchExpenseParam.Add("BranchExpenseDetailsId", expenseItem.Id);

                        await connection.ExecuteAsync(SqlConstants.Transaction.SP_BranchExpenseMaster, branchExpenseParam, commandType: CommandType.StoredProcedure);
                    }

                    if (expenseMode == "cash")
                    {
                        var expenseId = branchExpenseModel.Select(x => x.BranchExpenseId).FirstOrDefault();
                        var result = await _IaccountEffectService.PushDataToWebtransAndAccountEffect(expenseId, SqlMode.Insert, DocumentType.BranchExpense);

                        return result.IsSuccess
                            ? CommandResult.Success
                           : CommandResult.Fail(result.FailureReason);
                    }

                    return CommandResult.Success;
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }


        //public async Task<CommandResult> GetBranchExpenseSelectedList(int id)
        //{
        //    var branchExpenseModel = new CreateBranchExpenseModel();
        //    try
        //    {
        //        using (var connection = _dbConnectionString.GetConnection())
        //        {
        //            var result = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BranchExpenseMaster,
        //                new
        //                {
        //                    mode = "userSelectedDataList",
        //                    Id = id
        //                }, commandType: CommandType.StoredProcedure);

        //            branchExpenseModel = result.ReadFirstOrDefault<CreateBranchExpenseModel>();

        //            if (branchExpenseModel != null)
        //            {
        //                var branchExpenseDetails = result.Read<BranchExpenseDetailsModel>().ToList();
        //                var branchExpenseCostTransactions = result.Read<BranchExpenseCostTransactionModel>().ToList();
        //                foreach (var voucherDetail in branchExpenseDetails)
        //                {
        //                    branchExpenseModel.BranchExpenseDetails = branchExpenseDetails.Where(x => x.BranchExpenseId == branchExpenseModel.Id).ToList();
        //                }

        //                foreach (var transaction in branchExpenseModel.BranchExpenseDetails)
        //                {
        //                    transaction.BranchExpenseCostTransaction = branchExpenseCostTransactions.Where(x => x.BranchExpenseId == transaction.BranchExpenseId).ToList();
        //                }
        //            }
        //            return CommandResult.SuccessWithOutput(branchExpenseModel);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _log.LogException(ex);
        //        return CommandResult.Fail(ex.Message);
        //    }
        //}

        /// <summary>
        /// Function used to update branch expense and update data to web trans and account effect
        /// </summary>
        /// <param name="branchExpense"></param>
        /// <returns></returns>
        //public async Task<CommandResult> UpdateBranchExpense(CreateBranchExpenseModel branchExpense)
        //{
        //    try
        //    {
        //        var model = _mapper.Map<BranchExpenseAggregate>(branchExpense);
        //        await _branchExpenseRepository.UpdateBranchExpenseDetails(model);
        //        if (branchExpense.ExpenseMode.ToLower() == "cash")
        //        {
        //            var result = await _accountEffectService.PushDataToWebtransAndAccountEffect(model.Id, SqlMode.Update, DocumentType.BranchExpense);
        //            if (result.IsSuccess)
        //                return CommandResult.Success;
        //            else
        //                return CommandResult.Fail(result.FailureReason);
        //        }
        //        else
        //        {
        //            return CommandResult.Success;
        //        }
        //    }
        //    catch (SqlException sqlEx)
        //    {
        //        ExceptionHelper.PopulateCustomDataExceptionObject(branchExpense, ref sqlEx);
        //        _log.LogDetailedException(sqlEx);
        //        return CommandResult.Fail(sqlEx.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        _log.LogException(ex);
        //        return CommandResult.Fail(ex.Message);
        //    }
        //}

        /// <summary>
        /// Use this function to handle status in branch expense save time 
        /// </summary>
        /// <param name="branchExpenseId"></param>
        /// <returns></returns>
        public async Task UpdateBranchExpenseStatusManage(int branchExpenseId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_BranchExpenseMaster, new
                    {
                        BranchExpenseId = branchExpenseId,
                    }, commandType: CommandType.StoredProcedure);

                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
        }

        private async Task<CommandResult> CheckRequisitionExists(CreateBranchExpenseModel branchExpense)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    foreach (var detail in branchExpense.BranchExpenseDetails)
                    {
                        await connection.ExecuteAsync(SqlConstants.Transaction.SP_BranchExpenseMaster, new
                        {
                            RequesitionNo = detail.RequesitionNo,
                            mode = "checkRequisitionNoExists"
                        }, commandType: CommandType.StoredProcedure);
                    }
                    return CommandResult.Success;
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetCheckChargeHeadDoubleEntry(int chargeHeadId, int branchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var chargeHeadList = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_BranchExpenseMaster,
                    new { mode = "checkChargeHeadDoubleEntry", ChargeHeadId = chargeHeadId, BranchId = branchId }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(chargeHeadList.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }


        public async Task<dynamic> GetBranchExpenseSelectedList(int id)
        {
            dynamic branchExpenseModel = new ExpandoObject();
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BranchExpenseMaster,
                        new
                        {
                            mode = "userSelectedDataList",
                            Id = id
                        }, commandType: CommandType.StoredProcedure);

                    branchExpenseModel = result.ReadFirstOrDefault<dynamic>();

                    if (branchExpenseModel != null)
                    {
                        var branchExpenseDetails = result.Read<dynamic>().ToList();
                        var branchExpenseCostTransactions = result.Read<dynamic>().ToList();
                        foreach (var voucherDetail in branchExpenseDetails)
                        {
                            branchExpenseModel.BranchExpenseDetails = branchExpenseDetails.Where(x => x.BranchExpenseId == branchExpenseModel.Id).ToList();
                        }

                        foreach (var transaction in branchExpenseModel.BranchExpenseDetails)
                        {
                            transaction.BranchExpenseCostTransaction = branchExpenseCostTransactions.Where(x => x.BranchExpenseId == transaction.BranchExpenseId).ToList();
                        }
                    }
                    return CommandResult.SuccessWithOutput(branchExpenseModel);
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

    