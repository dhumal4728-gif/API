using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Transaction
{
    public class BillBookingRepository : IBillBookingRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public BillBookingRepository(IDbConnectionString dbConnectionString) => _dbConnectionString = dbConnectionString;

        public async Task<int> AddBillBooking(BillBookingAggregate billBooking)
        {
            int BillBookingId = 0;
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();

                    dynamicParams.Add("ModeOfDocument", billBooking.ModeOfDocument);
                    dynamicParams.Add("DocumentDate", billBooking.DocumentDate);
                    dynamicParams.Add("MRNNumber", billBooking.MRNNumber);
                    dynamicParams.Add("VendorId", billBooking.VendorId);
                    dynamicParams.Add("Remark", billBooking.Remark);
                    dynamicParams.Add("TotalGSTAmt", billBooking.TotalGSTAmt);
                    dynamicParams.Add("Discount", billBooking.Discount);
                    dynamicParams.Add("GrandTotal", billBooking.GrandTotal);
                    dynamicParams.Add("CostCenterId", billBooking.CostCenterId);
                    dynamicParams.Add("StatusId", billBooking.StatusId);
                    dynamicParams.Add("CreatedBy", billBooking.CreatedBy);
                    dynamicParams.Add("FinancialYear", billBooking.FinancialYear);
                    dynamicParams.Add("LoginBranchId", billBooking.LoginBranchId);
                    dynamicParams.Add("VendorName", billBooking.VendorName);
                    dynamicParams.Add("MRNUser", billBooking.MRNUser);
                    dynamicParams.Add("UserName", billBooking.UserName);
                    dynamicParams.Add("RefBillBookCode", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                    dynamicParams.Add("BillBookingId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBillBookingMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                    var DocumentNo = dynamicParams.Get<string>("RefBillBookCode");
                    BillBookingId = dynamicParams.Get<int>("BillBookingId");

                    if (!string.IsNullOrEmpty(DocumentNo) && BillBookingId != 0)
                    {
                        //SAVE BILL BOOKING DETAIL ENTRY
                        foreach (var billBookingDetail in billBooking.BillBookingDetails)
                        {
                            var billBookingDetailParams = new DynamicParameters();
                            billBookingDetailParams.Add("BillBookingId", BillBookingId);
                            billBookingDetailParams.Add("InvoiceNo", billBookingDetail.InvoiceNo);
                            billBookingDetailParams.Add("PONo", billBookingDetail.PONo);
                            billBookingDetailParams.Add("MRNNumber", billBookingDetail.MRNNumber);
                            billBookingDetailParams.Add("UniqueAssetCode", billBookingDetail.UniqueAssetCode);
                            billBookingDetailParams.Add("ItemId", billBookingDetail.ItemId);
                            billBookingDetailParams.Add("TotalQty", billBookingDetail.totalQty);
                            billBookingDetailParams.Add("Qty", billBookingDetail.Qty);
                            billBookingDetailParams.Add("DamagedQty", billBookingDetail.DamagedQty);
                            billBookingDetailParams.Add("ShortQty", billBookingDetail.ShortQty);
                            billBookingDetailParams.Add("PricePerUnit", billBookingDetail.PricePerUnit);
                            billBookingDetailParams.Add("Discount", billBookingDetail.Discount);
                            billBookingDetailParams.Add("PayAmount", billBookingDetail.PayAmount);
                            billBookingDetailParams.Add("CGST", billBookingDetail.CGST);
                            billBookingDetailParams.Add("IGST", billBookingDetail.IGST);
                            billBookingDetailParams.Add("UGST", billBookingDetail.UGST);
                            billBookingDetailParams.Add("SGST", billBookingDetail.SGST);
                            billBookingDetailParams.Add("TotalAmount", billBookingDetail.TotalAmount);
                            billBookingDetailParams.Add("StatusId", billBookingDetail.StatusId);
                            billBookingDetailParams.Add("LedgerId", billBookingDetail.LedgerId);
                            billBookingDetailParams.Add("CreatedBy", billBooking.CreatedBy);
                            billBookingDetailParams.Add("FinancialYear", billBooking.FinancialYear);
                            billBookingDetailParams.Add("BillBookingDetailId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBillBookingDetail, billBookingDetailParams, commandType: CommandType.StoredProcedure);
                            var BillBookingDetailId = billBookingDetailParams.Get<int>("BillBookingDetailId");
                            if (billBookingDetail.BillBookingCostTransaction != null && billBookingDetail.BillBookingCostTransaction.Count > 0)
                            {
                                foreach (var billBookingCostTransaction in billBookingDetail.BillBookingCostTransaction)
                                {
                                    var billBookingCostParam = new DynamicParameters();
                                    billBookingCostParam.Add("BillBookingId", BillBookingId);
                                    billBookingCostParam.Add("BillBookingDetailId", BillBookingDetailId);
                                    billBookingCostParam.Add("CostCenterId", billBookingCostTransaction.CostCenterId);
                                    billBookingCostParam.Add("AccountType", billBookingCostTransaction.AccountType);
                                    billBookingCostParam.Add("Amount", billBookingCostTransaction.Amount);
                                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBillBookingCostTransaction, billBookingCostParam, commandType: CommandType.StoredProcedure);
                                }
                            }
                        }
                    }
                    return BillBookingId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Function used to update bill booking details
        /// </summary>
        /// <param name="billBooking"></param>
        /// <returns></returns>
        public async Task UpdateBillBookingDetails(BillBookingAggregate billBooking)
        {            
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();                    
                    dynamicParams.Add("Remark", billBooking.Remark);
                    dynamicParams.Add("TotalGSTAmt", billBooking.TotalGSTAmt);
                    dynamicParams.Add("Discount", billBooking.Discount);
                    dynamicParams.Add("GrandTotal", billBooking.GrandTotal);
                    dynamicParams.Add("ModifiedBy", billBooking.ModifiedBy);
                    dynamicParams.Add("FinancialYear", billBooking.FinancialYear);
                    dynamicParams.Add("LoginBranchId", billBooking.LoginBranchId);
                    dynamicParams.Add("Id", billBooking.Id);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));

                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_BillBookingMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                    
                    //SAVE BILL BOOKING DETAIL ENTRY
                    foreach (var billBookingDetail in billBooking.BillBookingDetails)
                    {
                        var billBookingDetailParams = new DynamicParameters();
                        billBookingDetailParams.Add("BillBookingId", billBooking.Id);
                        billBookingDetailParams.Add("InvoiceNo", billBookingDetail.InvoiceNo);
                        billBookingDetailParams.Add("PONo", billBookingDetail.PONo);
                        billBookingDetailParams.Add("MRNNumber", billBookingDetail.MRNNumber);
                        billBookingDetailParams.Add("UniqueAssetCode", billBookingDetail.UniqueAssetCode);
                        billBookingDetailParams.Add("ItemId", billBookingDetail.ItemId);
                        billBookingDetailParams.Add("Qty", billBookingDetail.Qty);
                        billBookingDetailParams.Add("PricePerUnit", billBookingDetail.PricePerUnit);
                        billBookingDetailParams.Add("Discount", billBookingDetail.Discount);
                        billBookingDetailParams.Add("PayAmount", billBookingDetail.PayAmount);
                        billBookingDetailParams.Add("CGST", billBookingDetail.CGST);
                        billBookingDetailParams.Add("IGST", billBookingDetail.IGST);
                        billBookingDetailParams.Add("UGST", billBookingDetail.UGST);
                        billBookingDetailParams.Add("SGST", billBookingDetail.SGST);
                        billBookingDetailParams.Add("TotalAmount", billBookingDetail.TotalAmount);
                        billBookingDetailParams.Add("StatusId", billBookingDetail.StatusId);
                        billBookingDetailParams.Add("CreatedBy", billBooking.CreatedBy);
                        billBookingDetailParams.Add("FinancialYear", billBooking.FinancialYear);
                        billBookingDetailParams.Add("BillBookingDetailId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                        await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBillBookingDetail, billBookingDetailParams, commandType: CommandType.StoredProcedure);

                        var BillBookingDetailId = billBookingDetailParams.Get<int>("BillBookingDetailId");

                        if (billBookingDetail.BillBookingCostTransaction != null && billBookingDetail.BillBookingCostTransaction.Count > 0)
                        {
                            foreach (var billBookingCostTransaction in billBookingDetail.BillBookingCostTransaction)
                            {
                                var billBookingCostParam = new DynamicParameters();
                                billBookingCostParam.Add("BillBookingId", billBooking.Id);
                                billBookingCostParam.Add("BillBookingDetailId", BillBookingDetailId);
                                billBookingCostParam.Add("CostCenterId", billBookingCostTransaction.CostCenterId);
                                billBookingCostParam.Add("AccountType", billBookingCostTransaction.AccountType);
                                billBookingCostParam.Add("Amount", billBookingCostTransaction.Amount);
                                await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBillBookingCostTransaction, billBookingCostParam, commandType: CommandType.StoredProcedure);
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


        public async Task<dynamic> GetPagedBillBookingList(string searchText, string sortDirection, string sortProperty, string financialYear, int currentPage, int perPage)//, string search, string sortDir, string sortPro, string financialYear, string createdBy
        {
            try
            {
                dynamic billBookingModel = new ExpandoObject();
                using (var connection = _dbConnectionString.GetConnection())
                {


                    var billBooking = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BillBookingMaster,
                                    new
                                    {

                                        FinancialYear = financialYear,
                                        SearchText = searchText,
                                        SortDirection = sortDirection,
                                        SortProperty = sortProperty,
                                        CurrentPage = currentPage,
                                        PerPage = perPage,
                                        mode = "paging",

                                    }, commandType: CommandType.StoredProcedure);
                    billBookingModel.meta = billBooking.ReadFirstOrDefault<dynamic>();

                    billBookingModel.data = billBooking.Read<dynamic>().ToList();
                }
                return billBookingModel;
            }
            catch (Exception)
            {
                throw;
            }
        }

        //public async Task<dynamic> GetBillBooking(int id)
        //{
        //    try
        //    {
        //        using (var connection = _dbConnectionString.GetConnection())
        //        {
        //            dynamic billBookingModel = new ExpandoObject();


        //                var billBooking = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BillBookingMaster,
        //                new
        //                {
        //                    mode = "getBillBookingSelectedList",
        //                    BillBookingId = id
        //                }, commandType: CommandType.StoredProcedure);

        //            billBookingModel = billBooking.ReadFirstOrDefault<dynamic>();
        //            if (billBookingModel != null)
        //            {
        //                billBookingModel.BillBookingItems = billBooking.Read<dynamic>().ToList();
        //            }
        //            return billBookingModel;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //public async Task<dynamic> GetBillBooking(int id)
        //{
        //    try
        //    {
        //        using (var connection = _dbConnectionString.GetConnection())
        //        {
        //            dynamic billBookingModel = new ExpandoObject();

        //            var billBooking = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BillBookingMaster,
        //                new
        //                {
        //                    mode = "getBillBookingSelectedList",
        //                    BillBookingId = id
        //                }, commandType: CommandType.StoredProcedure);

        //            // Read the first result set (BillBookingMaster)
        //            billBookingModel = billBooking.ReadFirstOrDefault<dynamic>();

        //            if (billBookingModel != null)
        //            {
        //                // Read the second result set (BillBookingItems)
        //                billBookingModel.BillBookingItems = billBooking.Read<dynamic>().ToList();

        //                // Read the third result set (BillBookingCostTransaction)
        //                billBookingModel.BillBookingCostTransactions = billBooking.Read<dynamic>().ToList();
        //            }
        //            return billBookingModel;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}
        public async Task<dynamic> GetBillBooking(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    // Initialize the dynamic object to hold the result
                    dynamic billBookingModel = new ExpandoObject();

                    // Execute the stored procedure and get the result sets
                    var billBooking = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BillBookingMaster,
                        new
                        {
                            mode = "getBillBookingSelectedList",
                            BillBookingId = id
                        }, commandType: CommandType.StoredProcedure);

                    // Read the first result set (BillBookingMaster)
                    billBookingModel = billBooking.ReadFirstOrDefault<dynamic>();

                    if (billBookingModel != null)
                    {
                        // Read the second result set (BillBookingItems)
                        var billBookingItems = billBooking.Read<dynamic>().ToList();
                        billBookingModel.BillBookingItems = billBookingItems;

                        // Read the third result set (BillBookingCostTransaction)
                        var billBookingCostTransactions = billBooking.Read<dynamic>().ToList();

                        // Add the BillBookingCostTransactions to the respective BillBookingItems
                        foreach (var item in billBookingItems)
                        {
                            item.billBookingCostTransaction = billBookingCostTransactions
                                .Where(cost => cost.BillBookingDetailId == item.Id) // Ensure the right mapping between BillBookingDetailId and Item Id
                                .ToList();
                        }
                    }

                    return billBookingModel;
                }
            }
            catch (Exception ex)
            {
                // Log or handle the error as needed
                throw new Exception("Error fetching bill booking data", ex);
            }
        }




    }
}
