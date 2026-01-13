using Admin.Core.Domain.Model.Transaction.BillPaymentRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
using static Hangfire.Storage.JobStorageFeatures;

namespace Admin.Core.Infrastructure.Repositories.Transaction
{
    public class BillPaymentRepository : IBillPaymentRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public BillPaymentRepository(IDbConnectionString dbConnectionString) => _dbConnectionString = dbConnectionString;
      
        public async Task<int> AddBillPayment(BillPaymentAggregate billPayment)
        {
            int BillPaymentId = 0;
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.OpenAsync();
                    using (var transaction = await connection.BeginTransactionAsync())
                    {
                        try { 
                        var dynamicParams = new DynamicParameters();

                        dynamicParams.Add("ModeOfDocument", billPayment.ModeOfDocument);
                        dynamicParams.Add("DocumentDate", billPayment.DocumentDate);
                        dynamicParams.Add("ModeOfPayment", billPayment.ModeOfPayment);
                        dynamicParams.Add("TransactionType", billPayment.TransactionType);
                        dynamicParams.Add("ChequeNo", billPayment.ChequeNo);
                        dynamicParams.Add("ChequeDate", billPayment.ChequeDate);
                        dynamicParams.Add("ChequeBank", billPayment.ChequeBank);
                        dynamicParams.Add("ChequeAmount", billPayment.ChequeAmount);
                        dynamicParams.Add("ChequeBankLedgerId", billPayment.ChequeBankLedgerId);
                        dynamicParams.Add("VendorId", billPayment.VendorId);
                        dynamicParams.Add("VendorLedgerId", billPayment.VendorLedgerId);
                        dynamicParams.Add("Remarks", billPayment.Remarks);
                        dynamicParams.Add("TotalAmount", billPayment.TotalAmount);
                        dynamicParams.Add("GSTAmount", billPayment.GSTAmount);
                        dynamicParams.Add("DiscountAmount", billPayment.DiscountAmount);
                        dynamicParams.Add("PayAmount", billPayment.PayAmount);
                        dynamicParams.Add("BalanceAmount", billPayment.BalanceAmount);
                        dynamicParams.Add("FinancialYear", billPayment.FinancialYear);
                        dynamicParams.Add("LoginBranchId", billPayment.LoginBranchId);
                        dynamicParams.Add("StatusId", billPayment.StatusId);
                        dynamicParams.Add("CreatedBy", billPayment.CreatedBy);
                        dynamicParams.Add("RefBillPaymentCode", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                        dynamicParams.Add("BillPaymentId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                        await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBillPayment, dynamicParams, commandType: CommandType.StoredProcedure, transaction: transaction);
                        var BillPaymentNo = dynamicParams.Get<string>("RefBillPaymentCode");
                        BillPaymentId = dynamicParams.Get<int>("BillPaymentId");

                        if (!string.IsNullOrEmpty(BillPaymentNo) && BillPaymentId != 0)
                        {
                            //SAVE BILL PAYMENT DETAIL ENTRY
                            foreach (var billPaymentDetail in billPayment.BillPaymentDetails)
                            {
                                var billpaymentDetailParams = new DynamicParameters();
                                billpaymentDetailParams.Add("BillPaymentId", BillPaymentId);
                                billpaymentDetailParams.Add("BillBookingId", billPaymentDetail.BillBookingId);
                                billpaymentDetailParams.Add("BillBookingNo", billPaymentDetail.BillBookingNo);
                                billpaymentDetailParams.Add("BillAmt", billPaymentDetail.BillAmt);
                                billpaymentDetailParams.Add("BillPaymentAmt", billPaymentDetail.BillPaymentAmt);
                                billpaymentDetailParams.Add("ChargeHeadId", billPaymentDetail.ChargeHeadId);
                                billpaymentDetailParams.Add("StatusId", billPaymentDetail.StatusId);
                                billpaymentDetailParams.Add("CreatedBy", billPayment.CreatedBy);
                                billpaymentDetailParams.Add("BillPaymentDetailId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                                await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBillPaymentDetail, billpaymentDetailParams, commandType: CommandType.StoredProcedure, transaction: transaction);
                                var BillPaymentDetailId = billpaymentDetailParams.Get<int>("BillPaymentDetailId");
                                if (billPaymentDetail.BillPaymentCostTransaction != null && billPaymentDetail.BillPaymentCostTransaction.Count > 0)
                                {
                                    foreach (var billPaymentCostTransaction in billPaymentDetail.BillPaymentCostTransaction)
                                    {
                                        var billPaymentCostParam = new DynamicParameters();
                                        billPaymentCostParam.Add("BillPaymentId", BillPaymentId);
                                        billPaymentCostParam.Add("BillPaymentDetailId", BillPaymentDetailId);
                                        billPaymentCostParam.Add("CostCenterId", billPaymentCostTransaction.CostCenterId);
                                        billPaymentCostParam.Add("AccountType", billPaymentCostTransaction.AccountType);
                                        billPaymentCostParam.Add("Amount", billPaymentCostTransaction.Amount);
                                        await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBillPaymentCostTransaction, billPaymentCostParam, commandType: CommandType.StoredProcedure, transaction: transaction);
                                    }
                                }
                            }
                        }
                        transaction.Commit();
                        return BillPaymentId;
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception)
            {
               
                throw;
            }
        }

        public async Task<dynamic> GetPagedBillPaymentList(string searchText, string sortDirection, string sortProperty, string financialYear, int currentPage, int perPage)//, string search, string sortDir, string sortPro, string financialYear, string createdBy
        {
            try
            {
                dynamic billPaymentModel = new ExpandoObject();
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var billPayment = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BillPaymentMaster,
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
                    billPaymentModel.meta = billPayment.ReadFirstOrDefault<dynamic>();
                    billPaymentModel.data = billPayment.Read<dynamic>().ToList();
                }
                return billPaymentModel;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetBillPayment(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    // Initialize the dynamic object to hold the result
                    dynamic billPaymentModel = new ExpandoObject();

                    // Execute the stored procedure and get the result sets
                    var billPayment = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BillPaymentMaster,
                        new
                        {
                            mode = "getBillPaymentSelectedList",
                            Id = id
                        }, commandType: CommandType.StoredProcedure);

                    // Read the first result set (BillBookingMaster)
                    billPaymentModel = billPayment.ReadFirstOrDefault<dynamic>();

                    if (billPaymentModel != null)
                    {
                        // Read the second result set (BillBookingItems)
                        var billPaymentDetails = billPayment.Read<dynamic>().ToList();
                        billPaymentModel.BillPaymentDetails = billPaymentDetails;

                        // Read the third result set (BillBookingCostTransaction)
                       
                    }

                    return billPaymentModel;
                }
            }
            catch (Exception ex)
            {
                // Log or handle the error as needed
                throw new Exception("Error fetching bill payment data", ex);
            }
        }

    }
}
