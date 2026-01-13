using Admin.Core.Domain.Model.Admin.GoodsReceivedRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class GoodsReceivedRepository : IGoodsReceivedRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public GoodsReceivedRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(GoodsReceivedAggregate model)
        {
            try
            {
                if (model != null && model.GoodsReceivedItems.Count > 0)
                {
                    var pendingItemCount = model.GoodsReceivedItems.Where(x => x.StatusId == 1).Count();

                    if (pendingItemCount != model.GoodsReceivedItems.Count)
                    {
                        using (var connection = _dbConnectionString.GetConnection())
                        {
                            await connection.OpenAsync();

                            using (var trans = connection.BeginTransaction())
                            {
                                try
                                {
                                    var param = new DynamicParameters();
                                    param.Add("OrderNumber", model.OrderNumber);
                                    param.Add("ReceiveOrderDate", model.ReceiveOrderDate);
                                    param.Add("InvoiceNo", model.InvoiceNo);
                                    param.Add("InvoiceDate", model.InvoiceDate);
                                    param.Add("VendorId", model.VendorId);
                                    param.Add("BranchId", model.BranchId);
                                    param.Add("Advance", model.Advance);
                                    param.Add("SubTotal", model.SubTotal);
                                    param.Add("CGST", model.CGST);
                                    param.Add("SGST", model.SGST);
                                    param.Add("UGST", model.UGST);
                                    param.Add("IGST", model.IGST);
                                    param.Add("Other", model.Other);
                                    param.Add("TotalAmount", model.TotalAmount);
                                    param.Add("GoodsReceivedBy", model.GoodsReceivedBy);
                                    param.Add("GoodsCheckedBy", model.GoodsCheckedBy);
                                    param.Add("CreatedBy", model.CreatedBy);
                                    param.Add("FinancialYear", model.FinancialYear);
                                    param.Add("POInvAmt", model.POInvAmt);
                                    param.Add("ActualInvoiceAmt", model.ActualInvoiceAmt);
                                    param.Add("Discount", model.Discount);
                                    param.Add("DiscountAmount", model.DiscountAmount);
                                    param.Add("DiscountPercentOrAmount", model.DiscountPercentOrAmount);
                                    param.Add("DispatchRequestId", model.DispatchRequestId);
                                     
                                    param.Add("MaterialReceivedId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                                    param.Add("MaterialReceivedNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);

                                    await connection.ExecuteAsync(SqlConstants.GoodReceived.SP_AddMaterialReceived, param, commandType: CommandType.StoredProcedure, transaction: trans);

                                    var materialReceivedId = param.Get<int>("MaterialReceivedId");
                                    var materialReceivedNumber = param.Get<string>("MaterialReceivedNumber");

                                    if (materialReceivedId != 0)
                                    {
                                        foreach (var item in model.GoodsReceivedItems)
                                        {
                                            var receivedItems = new DynamicParameters();
                                            receivedItems.Add("MaterialReceivedId", materialReceivedId);
                                            receivedItems.Add("OrderNumber", model.OrderNumber);
                                            receivedItems.Add("MaterialReceivedNumber", materialReceivedNumber);
                                            receivedItems.Add("BranchId", model.BranchId);
                                            receivedItems.Add("CategoryId", item.CategoryId);
                                            receivedItems.Add("SubCategoryId", item.SubCategoryId);
                                            receivedItems.Add("ItemId", item.ItemId);
                                            receivedItems.Add("PerUnitPrice", item.PerUnitPrice);
                                            receivedItems.Add("StatusId", item.StatusId);
                                            receivedItems.Add("TotalQty", item.TotalQty);
                                            receivedItems.Add("ReceivedQty", item.ReceivedQty);
                                            receivedItems.Add("DamagedQty", item.DamagedQty);
                                            receivedItems.Add("ShortQty", item.ShortQty);
                                            receivedItems.Add("OtherPerAmount", item.OtherPerAmount);
                                            receivedItems.Add("DiscountPerAmount", item.DiscountPerAmount);
                                            receivedItems.Add("CreatedBy", item.CreatedBy);
                                            receivedItems.Add("Remarks", item.Remarks);
                                            
                                            await connection.ExecuteAsync(SqlConstants.GoodReceived.SP_AddMaterialReceivedItems, receivedItems, commandType: CommandType.StoredProcedure, transaction: trans);
                                        }

                                        //This material recieved request is for PO so create unique asset code for these
                                        if (model.BranchId == 0 && model.OrderNumber.StartsWith("PO"))
                                        {
                                            foreach (var uniqueItem in model.GoodsReceivedItems)
                                            {
                                                // Generate unique asset code only for admin assets and IT assets
                                                // You can uncomment the condition to filter specific categories
                                                // if ((uniqueItem.CategoryId == 1 || uniqueItem.CategoryId == 4 || uniqueItem.CategoryId == 10 || uniqueItem.CategoryId == 9) || (uniqueItem.CategoryId == 13 && uniqueItem.SubCategoryId == 9))

                                                var totalReceivedQty = uniqueItem.ReceivedQty; // The received quantity for the item
                                                for (int i = 0; i < totalReceivedQty; i++) // Loop runs for received quantity times
                                                {
                                                    var uniqueItemParams = new DynamicParameters();
                                                uniqueItemParams.Add("CategoryId", uniqueItem.CategoryId);
                                                uniqueItemParams.Add("SubCategoryId", uniqueItem.SubCategoryId);
                                                uniqueItemParams.Add("ItemId", uniqueItem.ItemId);
                                                uniqueItemParams.Add("TotalQuantity", uniqueItem.TotalQty);
                                                uniqueItemParams.Add("ReceivedQuantity", uniqueItem.ReceivedQty);
                                                uniqueItemParams.Add("DamagedQuantity", uniqueItem.DamagedQty);
                                                uniqueItemParams.Add("ShortQuantity", uniqueItem.ShortQty);
                                               // uniqueItemParams.Add("ItemCode", uniqueItem.ItemCode);
                                               // uniqueItemParams.Add("SerialNo", uniqueItem.SerialNo);
                                               // uniqueItemParams.Add("IsUnderWarranty", uniqueItem.IsUnderWarranty);
                                               // uniqueItemParams.Add("WarrantyFromDate", uniqueItem.WarrantyFromDate);
                                               // uniqueItemParams.Add("WarrantyToDate", uniqueItem.WarrantyToDate);
                                                uniqueItemParams.Add("OrderNumber", model.OrderNumber);
                                                uniqueItemParams.Add("FinancialYear", model.FinancialYear);
                                               // uniqueItemParams.Add("AdditionalInfo", uniqueItem.AdditionalInfo);
                                                uniqueItemParams.Add("CreatedBy", model.CreatedBy);

                                                await connection.ExecuteAsync(SqlConstants.GoodReceived.SP_GenerateUniqueAssetCode, uniqueItemParams, commandType: CommandType.StoredProcedure, transaction: trans);
                                                }
                                            }
                                        }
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
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetAll(string financialYear)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var purcahesorder = await connection.QueryAsync<dynamic>(SqlConstants.GoodReceived.SP_MaterialReceivedMaster,
                                    new
                                    {
                                        mode = nameof(SqlMode.All),
                                        FinancialYear = financialYear
                                    }, commandType: CommandType.StoredProcedure);

                    return purcahesorder;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetPagedGoodsReceivedList(string mode,string searchText, string sortDirection, string sortProperty,int loginBranchId , string financialYear, string createdBy, int currentPage, int perPage)//, string search, string sortDir, string sortPro, string financialYear, string createdBy
        {
            try
            {
                dynamic goodsModel = new ExpandoObject();
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var goodsReceived = await connection.QueryMultipleAsync(SqlConstants.GoodReceived.SP_MaterialReceivedMaster,
                                    new
                                    {
                                        BranchId = loginBranchId,
                                        FinancialYear = financialYear,
                                        CreatedBy = createdBy,
                                        SearchText = searchText,
                                        SortDirection = sortDirection,
                                        SortProperty = sortProperty,
                                        CurrentPage = currentPage,
                                        PerPage = perPage,
                                        Mode = mode

                                    }, commandType: CommandType.StoredProcedure);
                    goodsModel.meta = goodsReceived.ReadFirstOrDefault<dynamic>();

                    goodsModel.data = goodsReceived.Read<dynamic>().ToList();
                }
                return goodsModel;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

   
}
