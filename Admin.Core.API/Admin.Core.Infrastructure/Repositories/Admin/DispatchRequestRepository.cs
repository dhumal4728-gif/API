using Admin.Core.Domain.Model.Admin.DispatchRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class DispatchRequestRepository : IDispatchRequestRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public DispatchRequestRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(DispatchRequestAggregate model)
        {
            try
            {
                var pendingItemCount = model.DispatchRequestItems.Where(x => x.StatusId == 1).Count();

                if (pendingItemCount != model.DispatchRequestItems.Count)
                {
                    using (var connection = _dbConnectionString.GetConnection())
                    {
                        await connection.OpenAsync();

                        using (var trans = connection.BeginTransaction())
                        {
                            try
                            {
                                var dispatchParams = new DynamicParameters();
                                dispatchParams.Add("RequisitionId", model.RequisitionId);
                                dispatchParams.Add("RequisitionNumber", model.RequisitionNumber);
                                dispatchParams.Add("BranchId", model.BranchId);
                                dispatchParams.Add("DocketGcNumber", model.DocketGcNumber);
                                dispatchParams.Add("ApprovedBy", model.ApprovedBy);
                                dispatchParams.Add("StatusId", model.StatusId);
                                dispatchParams.Add("FinancialYear", model.FinancialYear);
                                dispatchParams.Add("CreatedBy", model.CreatedBy);
                                dispatchParams.Add("LoginBranchId", model.LoginBranchId);
                                dispatchParams.Add("IsMultipleBranchDispatch", model.IsMultipleBranchDispatch);
                                dispatchParams.Add("RequisitionStatus", model.RequisitionStatus);
                                dispatchParams.Add("DispatchRequestId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                                
                                await connection.ExecuteAsync(SqlConstants.DispatchRequest.SP_AddDispatchRequest, dispatchParams, commandType: CommandType.StoredProcedure, transaction: trans);

                                var dispatchRequestId = dispatchParams.Get<int>("DispatchRequestId");

                                if (dispatchRequestId != 0)
                                {
                                    foreach (var dispatchItem in model.DispatchRequestItems)
                                    {
                                        //PENDING STATUS ITEMS WILL NOT BE DISPATCHED ONLY REJECTED, DISPATCHED ITEMS WILL BE HANDLED
                                        if (dispatchItem.StatusId != 1)
                                        {
                                            var dispatchItemParams = new DynamicParameters();
                                            dispatchItemParams.Add("DispatchRequestId", dispatchRequestId);
                                            dispatchItemParams.Add("RequisitionId", model.RequisitionId);
                                            dispatchItemParams.Add("AssetCode", dispatchItem.AssetCode);
                                            dispatchItemParams.Add("CategoryId", dispatchItem.CategoryId);
                                            dispatchItemParams.Add("SubCategoryId", dispatchItem.SubCategoryId);
                                            dispatchItemParams.Add("ItemId", dispatchItem.ItemId);
                                            dispatchItemParams.Add("StatusId", dispatchItem.StatusId);
                                            dispatchItemParams.Add("BranchId", model.BranchId);
                                            dispatchItemParams.Add("OrderQuantity", dispatchItem.OrderQuantity);
                                            dispatchItemParams.Add("DispatchQuantity", dispatchItem.DispatchQuantity);
                                            dispatchItemParams.Add("Remarks", dispatchItem.Remarks);
                                            dispatchItemParams.Add("RequestType", dispatchItem.RequestType);
                                            dispatchItemParams.Add("Department", model.Department);
                                            dispatchItemParams.Add("PurchaseType", model.PurchaseType);
                                            dispatchItemParams.Add("UniqueAssetCodes", dispatchItem.UniqueAssetCode);
                                            dispatchItemParams.Add("CreatedBy", model.CreatedBy);
                                            dispatchItemParams.Add("ItemStock", dispatchItem.ItemStock);
                                         

                                            await connection.ExecuteAsync(SqlConstants.DispatchRequest.SP_AddDispatchRequestItems, dispatchItemParams, commandType: CommandType.StoredProcedure, transaction: trans);
                                        }
                                    }


                                    //CHECKING IF THE DISPATCH REQUEST IS ALREADY SAVED BY DIFFERENT ADMIN TO GET THE ITEMS DISPATCHED AND REJECTED COUNT
                                    //var dispatchRequestDetails = connection.Query<DispatchRequestItem>(SqlConstants.DispatchRequest.SP_DispatchRequestMaster,
                                    //    new
                                    //    {
                                    //        mode = "getDispatchItemDetailsById",
                                    //        requisitionId = model.RequisitionId
                                    //    }, commandType: CommandType.StoredProcedure).ToList();

                                    //int rejectedCount = 0;
                                    //int dispatchCount = 0;

                                    ////CHECKING THE COUNT OF REJECTED REQUEST SO THAT THE ENTIRE REQUISITION WILL BE REJECTED
                                    //if (dispatchRequestDetails != null && dispatchRequestDetails.Count() > 0)
                                    //{
                                    //    rejectedCount = dispatchRequestDetails.Where(x => x.StatusId == 3).Count();
                                    //    dispatchCount = dispatchRequestDetails.Count;
                                    //}

                                    //var rejectedDispatchCount = model.DispatchRequestItems.Where(x => x.StatusId == 3).Count();
                                    //var dispatchItemsCount = model.DispatchRequestItems.Count;

                                    //if ((rejectedCount + rejectedDispatchCount) == (dispatchItemsCount + dispatchCount))
                                    //{


                                    await connection.ExecuteAsync(SqlConstants.DispatchRequest.SP_UpdateDispatchRequestStatus,
                                   new
                                   {
                                       mode = "rejectRequisition",
                                       model.RequisitionId,
                                       model.PurchaseType
                                   }, commandType: CommandType.StoredProcedure, transaction: trans);


                                    //}
                                }
                                trans.Commit();
                            }
                            catch (Exception)
                            {
                                trans.Rollback();
                                throw;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetPagedDispatchRequestList(string searchText, string sortDirection, string sortProperty, string financialYear,string userRoleIds, int currentPage, int perPage)//, string search, string sortDir, string sortPro, string financialYear, string createdBy
        {
            try
            {
                dynamic dispatchModel = new ExpandoObject();
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var dispatch = await connection.QueryMultipleAsync(SqlConstants.DispatchRequest.SP_DispatchRequestMaster,
                                    new
                                    {

                                        FinancialYear = financialYear,
                                        adminId = userRoleIds,
                                        SearchText = searchText,
                                        SortDirection = sortDirection,
                                        SortProperty = sortProperty,
                                        CurrentPage = currentPage,
                                        PerPage = perPage,
                                        mode = "paging",

                                    }, commandType: CommandType.StoredProcedure);
                    dispatchModel.meta = dispatch.ReadFirstOrDefault<dynamic>();
                    dispatchModel.data = dispatch.Read<dynamic>().ToList();
                }
                return dispatchModel;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
