using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;
using static Hangfire.Storage.JobStorageFeatures;

namespace Admin.Core.Application.Services
{
    public class DispatchRequestService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;
        public Pagination Pagination { get; set; }

        public DispatchRequestService(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async  Task<dynamic> GetDispatchRequestAdminApprovalList(Pagination pagination)
        {
            dynamic dispatchModel = new ExpandoObject();
            try
            {
                using (var conn = _dbConnectionString.GetConnection())
                {
                    string userRoleIds = string.IsNullOrWhiteSpace(pagination.userRoleIds) ? "noRoles" : pagination.userRoleIds;
                    string searchText = string.IsNullOrWhiteSpace(pagination.SearchText) ? null : pagination.SearchText;


                    var dispatchList = await conn.QueryMultipleAsync(SqlConstants.DispatchRequest.SP_DispatchRequestApproval, new { mode = "dispatchAdminApprovalList",
                        userRoleIds = userRoleIds,
                        branchId =pagination.LoginBranchId,
                        userId =pagination.LoginId,
                        pagination.SearchText,
                        pagination.SortDirection,
                        pagination.SortProperty,
                        pagination.FinancialYear,
                        pagination.CurrentPage,
                        pagination.PerPage

                    }, commandType: CommandType.StoredProcedure);

                    dispatchModel.meta = dispatchList.ReadFirstOrDefault<dynamic>();

                    dispatchModel.data = dispatchList.Read<dynamic>().ToList();
                }
                return dispatchModel;
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetDispatchRequestDetails(string userRoleIds, int branchId, int requisitionId, string createdBy)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    if (string.IsNullOrEmpty(userRoleIds))
                    {
                        dynamic dispatchRecords = new ExpandoObject();
                        dispatchRecords.DispatchDetails = new ExpandoObject();

                        var dispatchDetails = await connection.QueryMultipleAsync(SqlConstants.DispatchRequest.SP_DispatchRequestApproval,
                        new
                        {
                            mode = "dispatchRequestDetails",
                            userRoleIds,
                            branchId,
                            requisitionId,
                            createdBy
                        }, commandType: CommandType.StoredProcedure);

                        dispatchRecords = dispatchDetails.ReadFirstOrDefault();
                        var DispatchDetails = dispatchDetails.Read().ToList();
                        
                        if (DispatchDetails != null && DispatchDetails.Count > 0)
                            dispatchRecords.DispatchDetails = DispatchDetails;

                        return CommandResult.SuccessWithOutput(dispatchRecords);
                    }
                    else
                    {
                        dynamic dispatchRecords = new ExpandoObject();
                        dispatchRecords.DispatchRequestItems = new ExpandoObject();

                        // Using QueryMultiple to read both result sets
                        using (var multi = await connection.QueryMultipleAsync(SqlConstants.DispatchRequest.SP_DispatchRequestApproval,
                            new
                            {
                                mode = "dispatchRequestDetails",
                                userRoleIds,
                                branchId,
                                requisitionId,
                                createdBy
                            }, commandType: CommandType.StoredProcedure))
                        {
                            // Read the first result set (dispatchRecord)
                            var dispatchRecord = await multi.ReadFirstOrDefaultAsync<dynamic>();

                            // Read the second result set (DispatchDetails)
                            var dispatchDetails = multi.Read<dynamic>().ToList();

                            // Assign the dispatchRecord and dispatchDetails to dispatchRecords
                            if (dispatchRecord != null)
                            {
                                dispatchRecords = dispatchRecord;
                            }

                            if (dispatchDetails != null && dispatchDetails.Count > 0)
                            {
                                dispatchRecords.DispatchRequestItems = dispatchDetails;
                            }
                        }

                        return CommandResult.SuccessWithOutput(dispatchRecords);
                    }


                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetDispatchRequestById(int requisitionId, string adminId, int dispatchRequestId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dispatchDetails = await connection.QueryAsync<dynamic>(SqlConstants.DispatchRequest.SP_DispatchRequestMaster,
                        new
                        {
                            mode = EnumHelper.GetEnumDescription(SqlMode.Select),
                            requisitionId,
                            adminId,
                            DispatchRequestId = dispatchRequestId
                        }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(dispatchDetails);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetDispatchedMaterialReceived(int requisitionId, int dispatchRequestId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dispatchDetails = await connection.QueryAsync<dynamic>(SqlConstants.DispatchRequest.SP_DispatchRequestMaster,
                        new
                        {
                            mode = "getApprovedDispatchList",
                            requisitionId,
                            DispatchRequestId = dispatchRequestId
                        }, commandType: CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(dispatchDetails);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetItemWiseUACCode()//int categoryId, int subCategoryId, int itemId
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var itemUACCode = await connection.QueryAsync<dynamic>(SqlConstants.DispatchRequest.SP_UniqueAssetCodeMaster, new
                    {
                        mode = "getItemUACCode",
                        //CategoryId = categoryId,
                        //SubCategoryId = subCategoryId,
                        //ItemId = itemId
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(itemUACCode);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task UpdateChallanPrintedStatus(int dispatchRequestId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.DispatchRequest.SP_DispatchRequestMaster, new { mode = "updateChallanStatus", DispatchRequestId = dispatchRequestId }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
        }


        public async Task<dynamic> GetDispatchRequestList(int adminLoginId, int branchId, int userId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dispatchList = await connection.QueryAsync<dynamic>(SqlConstants.DispatchRequest.SP_DispatchRequestApproval, new
                    {
                        mode = "dispatchAdminApprovalList",
                        BranchId = branchId,
                        UserId = userId,
                        AdminLoginId=adminLoginId
                    }, commandType: CommandType.StoredProcedure);


                    return dispatchList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
