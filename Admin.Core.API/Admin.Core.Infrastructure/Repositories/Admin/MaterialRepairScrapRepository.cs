using Admin.Core.Domain.Model.Admin.MaterialRepairRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class MaterialRepairScrapRepository : IMaterialRepairScrapRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public MaterialRepairScrapRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task SaveMaterialRepairScrap(MaterialRepairScrapAggregate model)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                await connection.OpenAsync();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var dbParams = new DynamicParameters();
                        dbParams.Add("BranchId", model.BranchId);
                        dbParams.Add("RequisitionId", model.RequisitionId);
                        dbParams.Add("RequisitionNumber", model.RequisitionNumber);
                        dbParams.Add("FinancialYear", model.FinancialYear);
                        dbParams.Add("CreatedBy", model.CreatedBy);
                        dbParams.Add("StatusId", model.StatusId);
                        dbParams.Add("MaterialRepairScrapId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                        await connection.ExecuteAsync(SqlConstants.MaterialRepairScrap.SP_AddMaterialRepairsScrap, dbParams, commandType: CommandType.StoredProcedure, transaction: transaction);

                        var materialRepairScrapId = dbParams.Get<int>("MaterialRepairScrapId");
                        //var materialRepairScrapId = 0;

                        if (materialRepairScrapId != 0)
                        {
                            foreach (var repairScrapItem in model.Items)
                            {
                                var itemParams = new DynamicParameters();
                                itemParams.Add("MaterialRepairScrapId", materialRepairScrapId);
                                itemParams.Add("VendorId", repairScrapItem.VendorId);
                                itemParams.Add("BranchId", model.BranchId);
                                itemParams.Add("CategoryId", repairScrapItem.CategoryId);
                                itemParams.Add("SubCategoryId", repairScrapItem.SubCategoryId);
                                itemParams.Add("ItemId", repairScrapItem.ItemId);
                                itemParams.Add("Quantity", repairScrapItem.Quantity);
                                itemParams.Add("AssetCode", repairScrapItem.AssetCode);
                                itemParams.Add("UniqueAssetCode", repairScrapItem.UniqueAssetCode);
                                itemParams.Add("StatusId", repairScrapItem.StatusId);
                                itemParams.Add("IsRequestFromReplacement", repairScrapItem.IsRequestFromReplacement);
                                itemParams.Add("MaterialReplacementRequestId", repairScrapItem.MaterialReplacementRequestId);
                                itemParams.Add("RequisitionId", repairScrapItem.RequisitionId);
                                itemParams.Add("CreatedBy", repairScrapItem.CreatedBy);

                                await connection.ExecuteAsync(SqlConstants.MaterialRepairScrap.SP_AddMaterialRepairScrapItems, itemParams, commandType: CommandType.StoredProcedure, transaction: transaction);
                            }
                        }
                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task UpdateMaterialRepairScrap(MaterialRepairScrapAggregate model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dbParams = new DynamicParameters();
                    dbParams.Add("InvoiceNo", model.InvoiceNo);
                    dbParams.Add("InvoiceAmount", model.InvoiceAmount);
                    dbParams.Add("InvoiceDate", model.InvoiceDate);
                    dbParams.Add("InvoiceFilePath", model.InvoiceFilePath);
                    dbParams.Add("ModifiedBy", model.CreatedBy);
                    dbParams.Add("Id", model.Id);
                    dbParams.Add("mode", "masterUpdate");

                    await connection.ExecuteAsync(SqlConstants.MaterialRepairScrap.SP_MaterialRepairScrapMaster, dbParams, commandType: CommandType.StoredProcedure);

                    foreach (var repairScrapItem in model.Items)
                    {
                        var itemParams = new DynamicParameters();
                        itemParams.Add("MaterialRepairScrapId", model.Id);
                        itemParams.Add("RepairingCode", repairScrapItem.RepairingCode);
                        itemParams.Add("RepairingDate", repairScrapItem.RepairingDate);
                        itemParams.Add("InvoiceNo", repairScrapItem.InvoiceNo);
                        itemParams.Add("InvoiceAmount", repairScrapItem.InvoiceAmount);
                        itemParams.Add("InvoiceDate", repairScrapItem.InvoiceDate);
                        itemParams.Add("CategoryId", repairScrapItem.CategoryId);
                        itemParams.Add("SubCategoryId", repairScrapItem.SubCategoryId);
                        itemParams.Add("ItemId", repairScrapItem.ItemId);
                        itemParams.Add("Quantity", repairScrapItem.Quantity);
                        itemParams.Add("StatusId", repairScrapItem.StatusId);
                        itemParams.Add("ModifiedBy", repairScrapItem.ModifiedBy);
                        itemParams.Add("Id", repairScrapItem.Id);
                        itemParams.Add("mode", nameof(SqlMode.Update));

                        await connection.ExecuteAsync(SqlConstants.MaterialRepairScrap.SP_MaterialRepairScrapMaster, itemParams, commandType: CommandType.StoredProcedure);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
