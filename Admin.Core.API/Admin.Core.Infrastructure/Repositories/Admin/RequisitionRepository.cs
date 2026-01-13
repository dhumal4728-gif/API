using Admin.Core.Domain.Model.Admin.RequisitionRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class RequisitionRepository : IRequisitionRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public RequisitionRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task<Tuple<int, string>> AddRequisition(RequisitionAggregate requisition, int branchId, int loginUserId)
        {
            string requisitionNumber = string.Empty;
            int requisitionId = 0;
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.OpenAsync();

                    using (var trans = connection.BeginTransaction())
                    {
                        try
                        {
                            var dynamicParams = new DynamicParameters();
                            dynamicParams.Add("RequisitionDate", requisition.RequisitionDate);
                            dynamicParams.Add("RequisitionName", requisition.RequisitionName);
                            dynamicParams.Add("RequisitionDesignation", requisition.RequisitionDesignation);
                            dynamicParams.Add("BranchId", requisition.BranchId);
                            dynamicParams.Add("BranchType", requisition.BranchType);
                            dynamicParams.Add("PurchaseType", requisition.PurchaseType);
                            dynamicParams.Add("CreatedBy", requisition.CreatedBy);
                            dynamicParams.Add("FinancialYear", requisition.FinancialYear);
                            dynamicParams.Add("Department", requisition.Department);
                            dynamicParams.Add("ImagePath", requisition.ImagePath);
                            dynamicParams.Add("RequestType", requisition.RequestType);
                            dynamicParams.Add("IsFranchisee", requisition.IsFranchisee);
                            dynamicParams.Add("RequisitionNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                            dynamicParams.Add("ReqId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            if (branchId != 0)
                            {
                                await connection.ExecuteAsync(SqlConstants.Requisition.SP_NewBranchAddRequisition, dynamicParams, commandType: CommandType.StoredProcedure, transaction: trans);
                            }
                            else
                            {
                                await connection.ExecuteAsync(SqlConstants.Requisition.SP_AddRequisition, dynamicParams, commandType: CommandType.StoredProcedure, transaction: trans);
                            }

                            requisitionNumber = dynamicParams.Get<string>("RequisitionNumber");
                            requisitionId = dynamicParams.Get<int>("ReqId");

                            var adminAssetsTotalAmount = Math.Round(requisition.RequisitionItems.Where(x => x.CategoryId == 1).Sum(x => x.Quantity * x.PerUnitPrice), 2);

                            if (!string.IsNullOrEmpty(requisitionNumber) && requisitionId != 0)
                            {
                                foreach (var requisitionItem in requisition.RequisitionItems)
                                {
                                    var requisitionItemParams = new DynamicParameters();
                                    requisitionItemParams.Add("RequisitionId", requisitionId);
                                    requisitionItemParams.Add("RequisitionNumber", requisitionNumber);
                                    requisitionItemParams.Add("CategoryId", requisitionItem.CategoryId);
                                    requisitionItemParams.Add("SubCategoryId", requisitionItem.SubCategoryId);
                                    requisitionItemParams.Add("BranchId", requisition.BranchId);
                                    requisitionItemParams.Add("RequestType", requisitionItem.RequestType);
                                    requisitionItemParams.Add("ItemId", requisitionItem.ItemId);
                                    requisitionItemParams.Add("Quantity", requisitionItem.Quantity);
                                    requisitionItemParams.Add("BranchOpeningStock", requisitionItem.OpeningStock);
                                    requisitionItemParams.Add("Reason", requisitionItem.Reason);
                                    requisitionItemParams.Add("CreatedBy", requisition.CreatedBy);
                                    requisitionItemParams.Add("AdminAssetsTotal", adminAssetsTotalAmount);
                                    requisitionItemParams.Add("mode", nameof(SqlMode.Insert));
                                    if (branchId != 0)
                                    {
                                        requisitionItemParams.Add("LoginUserId", loginUserId);
                                        await connection.ExecuteAsync(SqlConstants.Requisition.SP_NewBranchAddRequisitionItems, requisitionItemParams, commandType: CommandType.StoredProcedure, transaction: trans);
                                    }
                                    else
                                    {
                                        requisitionItemParams.Add("AssetCode", requisitionItem.AssetCode);
                                        requisitionItemParams.Add("UniqueAssetCode", requisitionItem.UniqueAssetCode);
                                        requisitionItemParams.Add("UserId", requisitionItem.UserId);
                                        requisitionItemParams.Add("ImageName", requisitionItem.ImageName);

                                        await connection.ExecuteAsync(SqlConstants.Requisition.SP_AddRequisitionItems, requisitionItemParams, commandType: CommandType.StoredProcedure, transaction: trans);
                                    }
                                }

                                trans.Commit();

                                if (requisition.RequisitionItems.Count > 0)
                                {
                                    //2- Diwali Gifts
                                    //3- Stationary
                                    //9- Guest House & Pantry
                                    //11- IT Accessories
                                    var stationaryItemCount = requisition.RequisitionItems.Where(x => x.CategoryId == 2 || x.CategoryId == 3 || x.CategoryId == 9 || x.CategoryId == 11).Count();
                                    var requisitionCount = requisition.RequisitionItems.Count;

                                     await UpdateRequisitionStatus(stationaryItemCount, requisitionCount, requisitionId, requisition.IsFranchisee, requisition.RequisitionItems.Select(x => x.CategoryId).FirstOrDefault());
                                }
                            }
                        }
                        catch (Exception)
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
            return new Tuple<int, string>(requisitionId, requisitionNumber);
        }

        public async Task<IEnumerable<dynamic>> GetAllRequisition(string financialYear)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<RequisitionAggregate>(SqlConstants.Requisition.SP_RequisitionMaster, new
                    {
                        mode = nameof(SqlMode.All),
                        FinancialYear = financialYear
                    }, commandType: CommandType.StoredProcedure);

                    return result.ToList();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }



        public async Task<dynamic> GetRequisition(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    dynamic requisitionModel = new ExpandoObject();

                    var requisition = await connection.QueryMultipleAsync(SqlConstants.Requisition.SP_RequisitionMaster,
                        new
                        {
                            mode = nameof(SqlMode.Select),
                            Id = id
                        }, commandType: CommandType.StoredProcedure);

                    requisitionModel = requisition.ReadFirstOrDefault<dynamic>();
                    if (requisitionModel != null)
                    {
                        requisitionModel.RequisitionItems = requisition.Read<dynamic>().ToList();
                    }
                    return requisitionModel;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task RemoveRequisition(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Requisition.SP_RequisitionMaster, new
                    {
                        mode = nameof(SqlMode.Delete),
                        Id = id
                    }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateRequisition(RequisitionAggregate requisition)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.OpenAsync();

                    using (var trans = connection.BeginTransaction())
                    {
                        try
                        {
                            var dynamicParams = new DynamicParameters();
                            dynamicParams.Add("RequisitionDate", requisition.RequisitionDate);
                            dynamicParams.Add("RequisitionName", requisition.RequisitionName);
                            dynamicParams.Add("RequisitionDesignation", requisition.RequisitionDesignation);
                            dynamicParams.Add("BranchId", requisition.BranchId);
                            dynamicParams.Add("BranchType", requisition.BranchType);
                            dynamicParams.Add("PurchaseType", requisition.PurchaseType);
                            dynamicParams.Add("ModifiedBy", requisition.ModifiedBy);
                            dynamicParams.Add("Department", requisition.Department);
                            dynamicParams.Add("ImagePath", requisition.ImagePath);
                            dynamicParams.Add("Id", requisition.Id);
                            dynamicParams.Add("mode", nameof(SqlMode.Update));

                            await connection.ExecuteAsync(SqlConstants.Requisition.SP_RequisitionMaster, dynamicParams, commandType: CommandType.StoredProcedure, transaction: trans);

                            var adminAssetsTotalAmount = Math.Round(requisition.RequisitionItems.Where(x => x.CategoryId == 1).Sum(x => x.Quantity * x.PerUnitPrice), 2);

                            foreach (var requisitionItem in requisition.RequisitionItems)
                            {
                                var requisitionItemParams = new DynamicParameters();
                                requisitionItemParams.Add("RequisitionId", requisition.Id);
                                requisitionItemParams.Add("RequisitionNumber", requisition.RequisitionNumber);
                                requisitionItemParams.Add("CategoryId", requisitionItem.CategoryId);
                                requisitionItemParams.Add("SubCategoryId", requisitionItem.SubCategoryId);
                                requisitionItemParams.Add("BranchId", requisition.BranchId);
                                requisitionItemParams.Add("RequestType", requisitionItem.RequestType);
                                requisitionItemParams.Add("ItemId", requisitionItem.ItemId);
                                requisitionItemParams.Add("Quantity", requisitionItem.Quantity);
                                requisitionItemParams.Add("BranchOpeningStock", requisitionItem.OpeningStock);
                                requisitionItemParams.Add("Reason", requisitionItem.Reason);
                                requisitionItemParams.Add("CreatedBy", requisitionItem.CreatedBy);
                                requisitionItemParams.Add("AssetCode", requisitionItem.AssetCode);
                                requisitionItemParams.Add("UserId", requisitionItem.UserId);
                                requisitionItemParams.Add("AdminAssetsTotal", adminAssetsTotalAmount);
                                requisitionItemParams.Add("mode", nameof(SqlMode.Insert));

                                await connection.ExecuteAsync(SqlConstants.Requisition.SP_AddRequisitionItems, requisitionItemParams, commandType: CommandType.StoredProcedure, transaction: trans);
                            }

                            trans.Commit();

                            if (requisition.RequisitionItems.Count > 0)
                            {
                                //2- Diwali Gifts
                                //3- Stationary
                                //9- Guest House & Pantry
                                //11- IT Accessories
                                var stationaryItemCount = requisition.RequisitionItems.Where(x => x.CategoryId == 2 || x.CategoryId == 3 || x.CategoryId == 9 || x.CategoryId == 11).Count();
                                var requisitionCount = requisition.RequisitionItems.Count;

                                await UpdateRequisitionStatus(stationaryItemCount, requisitionCount, requisition.Id, requisition.IsFranchisee, requisition.RequisitionItems.Select(x => x.CategoryId).FirstOrDefault());
                            }
                        }
                        catch (Exception)
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void AddNewBranchRequisition(RequisitionAggregate requisition, int branchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("RequisitionDate", requisition.RequisitionDate);
                    dynamicParams.Add("RequisitionName", requisition.RequisitionName);
                    dynamicParams.Add("RequisitionDesignation", requisition.RequisitionDesignation);
                    dynamicParams.Add("BranchId", branchId);
                    dynamicParams.Add("BranchType", requisition.BranchType);
                    dynamicParams.Add("PurchaseType", requisition.PurchaseType);
                    dynamicParams.Add("CreatedBy", requisition.CreatedBy);
                    dynamicParams.Add("FinancialYear", requisition.FinancialYear);
                    dynamicParams.Add("Department", requisition.Department);
                    dynamicParams.Add("RequisitionNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                    dynamicParams.Add("ReqId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    connection.Execute(SqlConstants.Requisition.SP_NewBranchAddRequisition, dynamicParams, commandType: CommandType.StoredProcedure);

                    var requisitionNumber = dynamicParams.Get<string>("RequisitionNumber");
                    var requisitionId = dynamicParams.Get<int>("ReqId");

                    if (!string.IsNullOrEmpty(requisitionNumber) && requisitionId != 0)
                    {
                        foreach (var requisitionItem in requisition.RequisitionItems)
                        {
                            var requisitionItemParams = new DynamicParameters();
                            requisitionItemParams.Add("RequisitionId", requisitionId);
                            requisitionItemParams.Add("RequisitionNumber", requisitionNumber);
                            requisitionItemParams.Add("CategoryId", requisitionItem.CategoryId);
                            requisitionItemParams.Add("SubCategoryId", requisitionItem.SubCategoryId);
                            requisitionItemParams.Add("BranchId", requisition.BranchId);
                            requisitionItemParams.Add("RequestType", requisitionItem.RequestType);
                            requisitionItemParams.Add("ItemId", requisitionItem.ItemId);
                            requisitionItemParams.Add("Quantity", requisitionItem.Quantity);
                            requisitionItemParams.Add("BranchOpeningStock", requisitionItem.OpeningStock);
                            requisitionItemParams.Add("Reason", requisitionItem.Reason);
                            requisitionItemParams.Add("CreatedBy", requisitionItem.CreatedBy);
                            requisitionItemParams.Add("ItemPhotoPath", requisitionItem.ItemPhotoPath);
                            requisitionItemParams.Add("Reason", requisitionItem.Reason);
                            requisitionItemParams.Add("UserId", requisitionItem.UserId);
                            requisitionItemParams.Add("mode", nameof(SqlMode.Insert));
                            connection.Execute(SqlConstants.Requisition.SP_NewBranchAddRequisitionItems, requisitionItemParams, commandType: CommandType.StoredProcedure);
                        }
                    }
                }
            }
            catch (SqlException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }


        private async Task UpdateRequisitionStatus(int stationaryItemCount, int requisitionCount, int requisitionId, bool isFranchisee, int categoryId)
        {
            try
            {
                if (!isFranchisee)
                {
                    using (var connection = _dbConnectionString.GetConnection())
                    {
                        await connection.OpenAsync();

                        //using (var transaction = connection.BeginTransaction())
                        //{
                        //try
                        //{
                        await connection.ExecuteAsync(SqlConstants.Requisition.SP_RequisitionMaster, new
                        {
                            mode = "requisitionStatusUpdate",
                            StatusId = (stationaryItemCount == requisitionCount) ? 2 : 1,
                            Id = requisitionId,
                            CategoryId = categoryId
                        }, commandType: CommandType.StoredProcedure);//, transaction: transaction);

                            //    transaction.Commit();
                            //}
                            //catch (Exception)
                            //{
                            //    transaction.Rollback();
                            //    throw;
                            //}
                        //}
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<dynamic> GetPagedRequisitionList(string searchText, string sortDirection, string sortProperty, string financialYear, int loginBranchId, int currentPage, int perPage)//, string search, string sortDir, string sortPro, string financialYear, string createdBy
        {
            try
            {
                dynamic requisitionModel = new ExpandoObject();
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var requisition = await connection.QueryMultipleAsync(SqlConstants.Requisition.SP_RequisitionMaster,
                                    new
                                    {

                                        FinancialYear = financialYear,
                                        BranchId = loginBranchId,
                                        SearchText = searchText,
                                        SortDirection = sortDirection,
                                        SortProperty = sortProperty,
                                        CurrentPage = currentPage,
                                        PerPage = perPage,
                                        Mode = "paging"

                                    }, commandType: CommandType.StoredProcedure);
                    requisitionModel.meta = requisition.ReadFirstOrDefault<dynamic>();

                   requisitionModel.data = requisition.Read<dynamic>().ToList();
                }
                return requisitionModel;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateGMQuantity(RequisitionAggregate requisition)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    connection.Open();

                    using (var trans = connection.BeginTransaction())
                    {
                        try
                        {
                            var dynamicParams = new DynamicParameters();
                            dynamicParams.Add("RequisitionId", requisition.Id);
                            dynamicParams.Add("StatusId", requisition.StatusId);
                            dynamicParams.Add("Remarks", requisition.Remarks);

                            // connection.Execute(SqlConstants.Requisition.SP_RequisitionMasterApproval, dynamicParams, commandType: CommandType.StoredProcedure, transaction: trans);

                            // var adminAssetsTotalAmount = Math.Round(requisition.RequisitionItems.Where(x => x.CategoryId == 1).Sum(x => x.Quantity * x.PerUnitPrice), 2);

                            foreach (var requisitionItem in requisition.RequisitionItems)
                            {
                                var requisitionItemParams = new DynamicParameters();
                                requisitionItemParams.Add("RequisitionId", requisition.Id);
                                requisitionItemParams.Add("ItemId", requisitionItem.ItemId);
                                requisitionItemParams.Add("GMQuantity", requisitionItem.GMQuantity);
                                requisitionItemParams.Add("mode", "requisitionStatusUpdate");
                                connection.Execute(SqlConstants.Requisition.SP_RequisitionMasterApproval, requisitionItemParams, commandType: CommandType.StoredProcedure, transaction: trans);
                            }
                            dynamicParams.Add("mode", "requisitionStatusUpdate");
                            connection.Execute(SqlConstants.Requisition.SP_RequisitionMasterApproval, dynamicParams, commandType: CommandType.StoredProcedure, transaction: trans);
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
            catch (SqlException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
