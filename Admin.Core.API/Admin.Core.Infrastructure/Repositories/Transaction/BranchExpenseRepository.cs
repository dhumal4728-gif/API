using Admin.Core.Domain.Model.Transaction.BranchExpenseRepository;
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
    public class BranchExpenseRepository : IBranchExpenseRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public BranchExpenseRepository(IDbConnectionString dbConnectionString) => _dbConnectionString = dbConnectionString;

        public async Task<int> AddBranchExpense(BranchExpenseAggregate BranchExpense)
        {
            int BranchExpenseId = 0;
            if (BranchExpense.BranchExpenseDetails != null && BranchExpense.BranchExpenseDetails.Count > 0)
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.OpenAsync();
                    using (var trans = connection.BeginTransaction())
                    {
                        try
                        {
                            var dynamicParams = new DynamicParameters();

                            dynamicParams.Add("DocumentDate", BranchExpense.DocumentDate);
                            dynamicParams.Add("BranchId", BranchExpense.BranchId);
                            dynamicParams.Add("Remarks", BranchExpense.Remarks);
                            dynamicParams.Add("ExpenseMode", BranchExpense.ExpenseMode);
                            dynamicParams.Add("VoucherType", BranchExpense.VoucherType);
                            dynamicParams.Add("InvoiceNo", BranchExpense.InvoiceNo);
                            dynamicParams.Add("VendorId", BranchExpense.VendorId);
                            dynamicParams.Add("CreatedBy", BranchExpense.CreatedBy);
                            dynamicParams.Add("AdminApprovalId", BranchExpense.AdminApprovalId);
                            dynamicParams.Add("AdminApprovalDate", BranchExpense.AdminApprovalDate);
                            dynamicParams.Add("StatusId", BranchExpense.StatusId);
                            dynamicParams.Add("FinancialYear", BranchExpense.FinancialYear);
                            dynamicParams.Add("LoginBranchId", BranchExpense.LoginBranchId);
                            dynamicParams.Add("RefDocumentNo", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                            dynamicParams.Add("BranchExpenseId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                            await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBranchExpenseMaster, dynamicParams, commandType: CommandType.StoredProcedure, transaction: trans);

                            var DocumentNo = dynamicParams.Get<string>("RefDocumentNo");
                            BranchExpenseId = dynamicParams.Get<int>("BranchExpenseId");

                            if (!string.IsNullOrEmpty(DocumentNo) && BranchExpenseId != 0)
                            {
                                foreach (var BranchExpenseDetail in BranchExpense.BranchExpenseDetails)
                                {
                                    var BranchExpenseItemParams = new DynamicParameters();
                                    BranchExpenseItemParams.Add("BranchExpenseId", BranchExpenseId);
                                    BranchExpenseItemParams.Add("BillDate", BranchExpenseDetail.BillDate);
                                    BranchExpenseItemParams.Add("DocumentNo", DocumentNo);
                                    BranchExpenseItemParams.Add("RequesitionNo", BranchExpenseDetail.RequesitionNo);
                                    BranchExpenseItemParams.Add("ChargeheadId", BranchExpenseDetail.ChargeheadId);
                                    BranchExpenseItemParams.Add("Amount", BranchExpenseDetail.Amount);
                                    BranchExpenseItemParams.Add("AdminApprovalId", BranchExpenseDetail.AdminApprovalId);
                                    BranchExpenseItemParams.Add("AdminApprovalDate", BranchExpenseDetail.AdminApprovalDate);
                                    BranchExpenseItemParams.Add("ExpenseDocumentPath", BranchExpenseDetail.ExpenseDocumentPath);
                                    BranchExpenseItemParams.Add("StatusId", BranchExpenseDetail.StatusId);
                                    BranchExpenseItemParams.Add("CreatedBy", BranchExpense.CreatedBy);
                                    BranchExpenseItemParams.Add("BranchId", BranchExpense.BranchId);
                                    BranchExpenseItemParams.Add("ExpenseMode", BranchExpense.ExpenseMode);
                                    BranchExpenseItemParams.Add("BranchExpenseDetailId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBranchExpenseDetails, BranchExpenseItemParams, commandType: CommandType.StoredProcedure, transaction: trans);

                                    var BranchExpenseDetailId = BranchExpenseItemParams.Get<int>("BranchExpenseDetailId");
                                    if (BranchExpenseDetail.BranchExpenseCostTransaction != null && BranchExpenseDetail.BranchExpenseCostTransaction.Count > 0)
                                    {
                                        foreach (var branchExpenseCostTransaction in BranchExpenseDetail.BranchExpenseCostTransaction)
                                        {
                                            var branchExpenseCostParam = new DynamicParameters();
                                            branchExpenseCostParam.Add("BranchExpenseId", BranchExpenseId);
                                            branchExpenseCostParam.Add("BranchExpenseDetailId", BranchExpenseDetailId);
                                            branchExpenseCostParam.Add("CostCenterId", branchExpenseCostTransaction.CostCenterId);
                                            branchExpenseCostParam.Add("AccountType", branchExpenseCostTransaction.AccountType);
                                            branchExpenseCostParam.Add("Amount", branchExpenseCostTransaction.Amount);

                                            await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBranchExpenseCostTransaction, branchExpenseCostParam, commandType: CommandType.StoredProcedure, transaction: trans);
                                        }
                                    }
                                }
                            }
                            trans.Commit();
                            return BranchExpenseId;
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }
            }
            else
            {
                throw new Exception(SqlConstants.CommonErrorMessage.BranchExpenseDetailsError);
            }
        }

        public async Task UpdateBranchExpenseDetails(BranchExpenseAggregate BranchExpense)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                await connection.OpenAsync();
                using (var trans = connection.BeginTransaction())
                {
                    try
                    {
                        var dynamicParams = new DynamicParameters();

                        //dynamicParams.Add("DocumentDate", BranchExpense.DocumentDate);
                        dynamicParams.Add("BranchId", BranchExpense.BranchId);
                        dynamicParams.Add("Remark", BranchExpense.Remarks);
                        dynamicParams.Add("ExpenseMode", BranchExpense.ExpenseMode);
                        dynamicParams.Add("VoucherType", BranchExpense.VoucherType);
                        dynamicParams.Add("InvoiceNo", BranchExpense.InvoiceNo);
                        dynamicParams.Add("VendorId", BranchExpense.VendorId);
                        dynamicParams.Add("ModifiedBy", BranchExpense.ModifiedBy);
                        //dynamicParams.Add("AdminApprovalId", BranchExpense.AdminApprovalId);
                        //dynamicParams.Add("AdminApprovalDate", BranchExpense.AdminApprovalDate);
                        //dynamicParams.Add("StatusId", BranchExpense.StatusId);
                        dynamicParams.Add("FinancialYear", BranchExpense.FinancialYear);
                        dynamicParams.Add("LoginBranchId", BranchExpense.LoginBranchId);
                        dynamicParams.Add("Id", BranchExpense.Id);
                        dynamicParams.Add("mode", nameof(SqlMode.Update));

                        await connection.ExecuteAsync(SqlConstants.Transaction.SP_BranchExpenseMaster, dynamicParams, commandType: CommandType.StoredProcedure, transaction: trans);

                        foreach (var BranchExpenseDetail in BranchExpense.BranchExpenseDetails)
                        {
                            var BranchExpenseItemParams = new DynamicParameters();
                            BranchExpenseItemParams.Add("BranchExpenseId", BranchExpense.Id);
                            BranchExpenseItemParams.Add("BillDate", BranchExpenseDetail.BillDate);
                            BranchExpenseItemParams.Add("RequesitionNo", BranchExpenseDetail.RequesitionNo);
                            BranchExpenseItemParams.Add("ChargeheadId", BranchExpenseDetail.ChargeheadId);
                            BranchExpenseItemParams.Add("DocumentNo", BranchExpense.DocumentNo);
                            BranchExpenseItemParams.Add("Amount", BranchExpenseDetail.Amount);
                            BranchExpenseItemParams.Add("AdminApprovalId", BranchExpenseDetail.AdminApprovalId);
                            BranchExpenseItemParams.Add("AdminApprovalDate", BranchExpenseDetail.AdminApprovalDate);
                            BranchExpenseItemParams.Add("ExpenseDocumentPath", BranchExpenseDetail.ExpenseDocumentPath);
                            BranchExpenseItemParams.Add("StatusId", BranchExpenseDetail.StatusId);
                            BranchExpenseItemParams.Add("CreatedBy", BranchExpense.CreatedBy);
                            BranchExpenseItemParams.Add("BranchId", BranchExpense.BranchId);
                            BranchExpenseItemParams.Add("BranchExpenseDetailId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                            await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBranchExpenseDetails, BranchExpenseItemParams, commandType: CommandType.StoredProcedure, transaction: trans);

                            var BranchExpenseDetailId = BranchExpenseItemParams.Get<int>("BranchExpenseDetailId");

                            if (BranchExpenseDetail.BranchExpenseCostTransaction != null && BranchExpenseDetail.BranchExpenseCostTransaction.Count > 0)
                            {
                                foreach (var branchExpenseCostTransaction in BranchExpenseDetail.BranchExpenseCostTransaction)
                                {
                                    var branchExpenseCostParam = new DynamicParameters();
                                    branchExpenseCostParam.Add("BranchExpenseId", BranchExpense.Id);
                                    branchExpenseCostParam.Add("BranchExpenseDetailId", BranchExpenseDetailId);
                                    branchExpenseCostParam.Add("CostCenterId", branchExpenseCostTransaction.CostCenterId);
                                    branchExpenseCostParam.Add("AccountType", branchExpenseCostTransaction.AccountType);
                                    branchExpenseCostParam.Add("Amount", branchExpenseCostTransaction.Amount);
                                    
                                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBranchExpenseCostTransaction, branchExpenseCostParam, commandType: CommandType.StoredProcedure, transaction: trans);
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

        public async Task<dynamic> GetPagedBranchExpenseList(string searchText, string sortDirection, string sortProperty, int adminRoleId, string financialYear, int loginBranchId, int currentPage, int perPage)//, string search, string sortDir, string sortPro, string financialYear, string createdBy
        {
            try
            {
                dynamic branchExpenseModel = new ExpandoObject();
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var branchExpense = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_BranchExpenseMaster,
                                    new
                                    {
                                        RoleId = adminRoleId,
                                        FinancialYear = financialYear,
                                        BranchId = loginBranchId,
                                        SearchText = searchText,
                                        SortDirection = sortDirection,
                                        SortProperty = sortProperty,
                                        CurrentPage = currentPage,
                                        PerPage = perPage,
                                        Mode = "paging"

                                    }, commandType: CommandType.StoredProcedure);
                    branchExpenseModel.meta = branchExpense.ReadFirstOrDefault<dynamic>();

                    branchExpenseModel.data = branchExpense.Read<dynamic>().ToList();
                }
                return branchExpenseModel;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}