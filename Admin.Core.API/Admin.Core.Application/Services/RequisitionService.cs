using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Requisition;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Application.Services
{
    public class RequisitionService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public RequisitionService(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<dynamic> GetRequisitionApprovalList(int approvalOfficerId, int branchId, int statusId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                var result = await conn.QueryAsync<dynamic>(SqlConstants.Requisition.SP_RequisitionMasterApproval, new
                {
                    approvalOfficerId,
                    mode = "requisitionApprovalList",
                    branchId,
                    statusId
                }, commandType: CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<CommandResult> ApproveRejectRequisition(int requisitionId, int status, string remarks, int approvalOfficeId = 0, string requestChangedBy = "")
        {
            try
            {
                using (var conn = _dbConnectionString.GetConnection())
                {
                    await conn.ExecuteAsync(SqlConstants.Requisition.SP_RequisitionMasterApproval, new
                    {
                        mode = "requisitionStatusUpdate",
                        requisitionId,
                        statusId = status,
                        remarks,
                        ApprovalOfficerId = approvalOfficeId,
                        CreatedBy = requestChangedBy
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

        public async Task<CommandResult> GetRequisitionApprovalDetails(int requisitionId, int approvalOfficerId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    dynamic poApprovalModel = new ExpandoObject();
                    var po = await connection.QueryMultipleAsync(SqlConstants.Requisition.SP_RequisitionMasterApproval, new
                    {
                        mode = "requisitionApprovalDetails",
                        requisitionId,
                        approvalOfficerId
                    }, commandType: CommandType.StoredProcedure);

                    poApprovalModel = po.ReadFirstOrDefault<dynamic>();
                    if (poApprovalModel != null)
                    {
                        poApprovalModel.RequisitionItems = po.Read<dynamic>().ToList();
                    }
                    return CommandResult.SuccessWithOutput(poApprovalModel);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<IEnumerable<dynamic>> GetReqNumberList(string financialYear, int branchId, string createdBy)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Requisition.SP_RequisitionMaster,
                        new
                        {
                            mode = "unUsedReqNumberList",
                            FinancialYear = financialYear,
                            BranchId = branchId,
                            CreatedBy = createdBy
                        }, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
            return null;

        }

        public async Task<IEnumerable<dynamic>> GetReqNumberListforPopUp(string financialYear, int branchId, int userId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Requisition.SP_RequisitionMaster,
                        new
                        {
                            mode = "unUsedReqNumberListforPopUp",
                            FinancialYear = financialYear,
                            BranchId = branchId,
                            UserId = userId
                        }, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
            return null;

        }

        public async Task<CommandResult> GetRequisitionStatus(int categoryId, int branchId, string financialYear, string createdBy, int requestType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<string>(SqlConstants.Requisition.SP_GetRequisitionStatus,
                        new
                        {
                            CategoryId = categoryId,
                            BranchId = branchId,
                            FinancialYear = financialYear,
                            CreatedBy = createdBy,
                            RequestType = requestType
                        }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(result.FirstOrDefault());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> UpdateRequisitionItemDetails(List<CreateRequisitionItemModel> itemModel)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                await connection.OpenAsync();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        await connection.ExecuteAsync(SqlConstants.Requisition.SP_RequisitionMaster, new
                        {
                            mode = "deleteRequisitionById",
                            RequisitionId = itemModel.Select(x => x.RequisitionId).FirstOrDefault()
                        }, commandType: CommandType.StoredProcedure, transaction: transaction);

                        var dbParam = new DynamicParameters();

                        foreach (var requisitionItem in itemModel)
                        {
                            var requisitionItemParams = new DynamicParameters();
                            requisitionItemParams.Add("RequisitionId", requisitionItem.RequisitionId);
                            requisitionItemParams.Add("RequisitionNumber", requisitionItem.RequisitionNumber);
                            requisitionItemParams.Add("CategoryId", requisitionItem.CategoryId);
                            requisitionItemParams.Add("SubCategoryId", requisitionItem.SubCategoryId);
                            requisitionItemParams.Add("ItemId", requisitionItem.ItemId);
                            requisitionItemParams.Add("BranchId", requisitionItem.BranchId);
                            requisitionItemParams.Add("BranchOpeningStock", requisitionItem.OpeningStock);
                            requisitionItemParams.Add("Quantity", requisitionItem.Quantity);
                            requisitionItemParams.Add("Reason", requisitionItem.Reason);
                            requisitionItemParams.Add("CreatedBy", requisitionItem.CreatedBy);
                            requisitionItemParams.Add("ApprovalOfficerId", requisitionItem.ApprovalOfficerId);
                            requisitionItemParams.Add("AdminOfficerId", requisitionItem.AdminId);
                            requisitionItemParams.Add("RequestType", requisitionItem.RequestType);
                            requisitionItemParams.Add("mode", "insertRequisitionItems");


                            await connection.ExecuteAsync(SqlConstants.Requisition.SP_RequisitionMaster, requisitionItemParams, commandType: CommandType.StoredProcedure, transaction: transaction);
                        }
                        transaction.Commit();
                        return CommandResult.Success;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return CommandResult.Fail(ex.Message);
                    }
                }
            }
        }
    }
}
