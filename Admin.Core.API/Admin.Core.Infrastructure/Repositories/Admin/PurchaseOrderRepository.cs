using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public PurchaseOrderRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }
        public async Task<int> Add(PurchaseOrderAggregate purchase)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("RefQuotationNumber", purchase.RefQuotationNumber);
                    dynamicParams.Add("PurchaseOrderDate", purchase.PurchaseOrderDate);
                    dynamicParams.Add("PurchaseOrderBy", purchase.PurchaseOrderBy);
                    dynamicParams.Add("ApprovedBy", purchase.ApprovedBy);
                    dynamicParams.Add("Advance", purchase.Advance);
                    dynamicParams.Add("QuotationImagePath", purchase.QuotationImagePath);
                    dynamicParams.Add("SubTotal", purchase.SubTotal);
                    dynamicParams.Add("CGST", purchase.CGST);
                    dynamicParams.Add("SGST", purchase.SGST);
                    dynamicParams.Add("UGST", purchase.UGST);
                    dynamicParams.Add("IGST", purchase.IGST);
                    dynamicParams.Add("Other", purchase.Other);
                    dynamicParams.Add("Discount", purchase.Discount);
                    dynamicParams.Add("TotalAmount", purchase.TotalAmount);
                    dynamicParams.Add("VendorId", purchase.VendorId);
                    dynamicParams.Add("CreatedBy", purchase.CreatedBy);
                    dynamicParams.Add("FinancialYear", purchase.FinancialYear);
                    dynamicParams.Add("PORemarks", purchase.PORemarks);
                    dynamicParams.Add("TermsConditions", purchase.TermsConditions);
                    dynamicParams.Add("LoginUserId", purchase.LoginUserId);
                    dynamicParams.Add("DiscountPercentOrAmount", purchase.DiscountPercentOrAmount);
                    dynamicParams.Add("DiscountAmount", purchase.DiscountAmount);
                    dynamicParams.Add("POType", purchase.POType);
                    dynamicParams.Add("RefPONumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                    dynamicParams.Add("PurOrderId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));

                    await connection.ExecuteAsync(SqlConstants.Purchase.SP_AddPurchaseOrder, dynamicParams, commandType: CommandType.StoredProcedure);

                    var refPONumber = dynamicParams.Get<string>("RefPONumber");
                    var POId = dynamicParams.Get<int>("PurOrderId");

                    if (!string.IsNullOrEmpty(refPONumber) && POId != 0)
                    {
                        foreach (var purchaseItem in purchase.PurchaseOrderItems)
                        {
                            var purchaseItemParams = new DynamicParameters();
                            purchaseItemParams.Add("PurchaseOrderId", POId);
                            purchaseItemParams.Add("PurchaseOrderNumber", refPONumber);
                            purchaseItemParams.Add("CategoryId", purchaseItem.CategoryId);
                            purchaseItemParams.Add("SubCategoryId", purchaseItem.SubCategoryId);
                            purchaseItemParams.Add("ItemId", purchaseItem.ItemId);
                            purchaseItemParams.Add("Quantity", purchaseItem.Quantity);
                            purchaseItemParams.Add("PricePerUnit", purchaseItem.PricePerUnit);
                            purchaseItemParams.Add("ItemTotal", purchaseItem.ItemTotal);
                            purchaseItemParams.Add("Remarks", purchaseItem.Remarks);
                            purchaseItemParams.Add("CGST", purchaseItem.CGST);
                            purchaseItemParams.Add("SGST", purchaseItem.SGST);
                            purchaseItemParams.Add("UGST", purchaseItem.UGST);
                            purchaseItemParams.Add("IGST", purchaseItem.IGST);
                            purchaseItemParams.Add("OtherPerAmount", purchaseItem.OtherPerAmount);
                            purchaseItemParams.Add("DiscountPerAmount", purchaseItem.DiscountPerAmount);
                            purchaseItemParams.Add("CreatedBy", purchaseItem.CreatedBy);
                            purchaseItemParams.Add("mode", nameof(SqlMode.Insert));

                            await connection.ExecuteAsync(SqlConstants.Purchase.SP_AddPurchaseOrderItems, purchaseItemParams, commandType: CommandType.StoredProcedure);
                        }
                    }
                    return POId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Delete(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Purchase.SP_PurchaseOrderMaster, new { mode = nameof(SqlMode.Delete), Id = id }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> Get(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    dynamic poModel = new ExpandoObject();

                    var purchaseorder = await connection.QueryMultipleAsync(SqlConstants.Purchase.SP_PurchaseOrderMaster,
                                    new
                                    {
                                        mode = nameof(SqlMode.Select),
                                        Id = id
                                    }, commandType: CommandType.StoredProcedure);

                    poModel = purchaseorder.ReadFirstOrDefault<dynamic>();
                    if (poModel != null)
                    {
                        poModel.PurchaseOrderItems = purchaseorder.Read<dynamic>().ToList();
                    }
                    return poModel;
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

                    var purcahesorder = await connection.QueryAsync<dynamic>(SqlConstants.Purchase.SP_PurchaseOrderMaster,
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

        public async Task<dynamic> GetPagedPurchaseOrderList(string searchText, string sortDirection, string sortProperty, string financialYear, string createdBy, int currentPage, int perPage)//, string search, string sortDir, string sortPro, string financialYear, string createdBy
        {
            try
            {
                dynamic poModel = new ExpandoObject();
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var purchases = await connection.QueryMultipleAsync(SqlConstants.Purchase.SP_PurchaseOrderMaster,
                                    new
                                    {

                                        //FinancialYear = financialYear,
                                         CreatedBy = createdBy,
                                         SearchText = searchText,
                                         SortDirection = sortDirection,
                                         SortProperty = sortProperty,
                                        CurrentPage = currentPage,
                                         PerPage = perPage,
                                        mode = "paging",

                                    }, commandType: CommandType.StoredProcedure);
                    poModel.meta = purchases.ReadFirstOrDefault<dynamic>();

                    poModel.data = purchases.Read<dynamic>().ToList();
                }
                return poModel;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update(PurchaseOrderAggregate purchase)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("RefQuotationNumber", purchase.RefQuotationNumber);
                    dynamicParams.Add("PurchaseOrderDate", purchase.PurchaseOrderDate);
                    dynamicParams.Add("PurchaseOrderBy", purchase.PurchaseOrderBy);
                    dynamicParams.Add("ApprovedBy", purchase.ApprovedBy);
                    dynamicParams.Add("Advance", purchase.Advance);
                    dynamicParams.Add("SubTotal", purchase.SubTotal);
                    dynamicParams.Add("CGST", purchase.CGST);
                    dynamicParams.Add("SGST", purchase.SGST);
                    dynamicParams.Add("UGST", purchase.UGST);
                    dynamicParams.Add("IGST", purchase.IGST); 
                    dynamicParams.Add("Other", purchase.Other);
                    dynamicParams.Add("Discount", purchase.Discount);
                    dynamicParams.Add("VendorId", purchase.VendorId);
                    dynamicParams.Add("QuotationImagePath", purchase.QuotationImagePath);
                    dynamicParams.Add("PORemarks", purchase.PORemarks);
                    dynamicParams.Add("TermsConditions", purchase.TermsConditions);
                    dynamicParams.Add("TotalAmount", purchase.TotalAmount);
                    dynamicParams.Add("DiscountAmount", purchase.DiscountAmount);
                    dynamicParams.Add("DiscountPercentOrAmount", purchase.DiscountPercentOrAmount);
                    dynamicParams.Add("Id", purchase.Id);
                    dynamicParams.Add("ModifiedBy", purchase.ModifiedBy);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));

                    await connection.ExecuteAsync(SqlConstants.Purchase.SP_PurchaseOrderMaster, dynamicParams, commandType: CommandType.StoredProcedure);


                    foreach (var purchaseItem in purchase.PurchaseOrderItems)
                    {
                        var purchaseItemParams = new DynamicParameters();
                        purchaseItemParams.Add("PurchaseOrderId", purchase.Id);
                        purchaseItemParams.Add("PurchaseOrderNumber", purchase.PurchaseOrderNumber);
                        purchaseItemParams.Add("CategoryId", purchaseItem.CategoryId);
                        purchaseItemParams.Add("SubCategoryId", purchaseItem.SubCategoryId);
                        purchaseItemParams.Add("ItemId", purchaseItem.ItemId);
                        purchaseItemParams.Add("Quantity", purchaseItem.Quantity);
                        purchaseItemParams.Add("PricePerUnit", purchaseItem.PricePerUnit);
                        purchaseItemParams.Add("ItemTotal", purchaseItem.ItemTotal);
                        purchaseItemParams.Add("Remarks", purchaseItem.Remarks);
                        purchaseItemParams.Add("CGST", purchaseItem.CGST);
                        purchaseItemParams.Add("SGST", purchaseItem.SGST);
                        purchaseItemParams.Add("UGST", purchaseItem.UGST);
                        purchaseItemParams.Add("IGST", purchaseItem.IGST);

                        purchaseItemParams.Add("ModifiedBy", purchaseItem.ModifiedBy);
                        purchaseItemParams.Add("OtherPerAmount", purchaseItem.OtherPerAmount);
                        purchaseItemParams.Add("DiscountPerAmount", purchaseItem.DiscountPerAmount);
                        purchaseItemParams.Add("mode", nameof(SqlMode.Insert));

                        await connection.ExecuteAsync(SqlConstants.Purchase.SP_AddPurchaseOrderItems, purchaseItemParams, commandType: CommandType.StoredProcedure);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetPurchaseOrderNumber(string createdBy)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var purcahesorder = await connection.QueryAsync<dynamic>(SqlConstants.Purchase.SP_PurchaseOrderMaster,
                                    new
                                    {
                                        mode = "unUsedPONumberList",
                                        CreatedBy = createdBy
                                    }, commandType: CommandType.StoredProcedure);

                    return purcahesorder;
                }
            }
            catch (Exception)
            {
                throw;

            }
        }

        public async Task<IEnumerable<dynamic>> GetPurchaseApprovalListQuery(int approvalOfficerId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                   
                    
                    var purcahesorder = await connection.QueryAsync<dynamic>(SqlConstants.Purchase.SP_PurchaseOrderApproval,
                                    new
                                    {
                                      
                                        mode = "poApprovalList",
                                        ApprovalOfficerId = approvalOfficerId
                                    }, commandType: CommandType.StoredProcedure);

                    return purcahesorder;
                }
            }
            catch (Exception)
            {
                throw;

            }
        }

        public dynamic GetPOMaterialReceivedDetails(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    dynamic poModel;
                    var purchaseorder = connection.QueryMultiple(SqlConstants.Purchase.SP_PurchaseOrderMaster,
                                    new
                                    {
                                        mode = EnumHelper.GetEnumDescription(SqlMode.Select),
                                        Id = id
                                    }, commandType: CommandType.StoredProcedure);
                    poModel = purchaseorder.ReadFirstOrDefault<dynamic>();
                    if (poModel != null)
                    {
                        poModel.PurchaseOrderItems = purchaseorder.Read<dynamic>().ToList();
                    }
                    return poModel;
                }
            }

            catch (Exception)
            {
                throw;

            }
        }


        public async Task<dynamic> GetPurchaseApprovalDetailsQuery(int purchaseOrderId, string mode)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    dynamic poModel = new ExpandoObject();
                    var spmode = "";
                    if (mode == "getAllData")
                    {
                        spmode = "PurchaseOrderById";
                    }
                    else
                    {
                        spmode = "poApprovalDetails";
                    }
                    var purcahesOrder = await connection.QueryMultipleAsync(SqlConstants.Purchase.SP_PurchaseOrderApproval,
                                    new
                                    {
                                        mode = spmode,
                                        PurchaseOrderId = purchaseOrderId
                                    }, commandType: CommandType.StoredProcedure);

                    poModel = purcahesOrder.ReadFirstOrDefault<dynamic>();
                    if (poModel != null)
                    {
                        poModel.PurchaseOrderItems = purcahesOrder.Read<dynamic>().ToList();
                    }
                    return poModel;
                }
            }
            catch (Exception)
            {
                throw;

            }
        }
        public async Task UpdateApproveRejectPO(int purchaseorderId, int status, string remarks, string modifiedBy)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var purcahesorder = await connection.ExecuteAsync(SqlConstants.Purchase.SP_PurchaseOrderApproval,
                                    new
                                    {
                                        PurchaseOrderId = purchaseorderId,
                                        Status = status,
                                       Remarks = remarks,
                                        ModifiedBy = modifiedBy,
                                        mode = "poStatusUpdate",
                                       
                                    }, commandType: CommandType.StoredProcedure);

                 
                }
           
            }
            catch (Exception)
            {
                throw;

            }
        }

    }
}
