using Admin.Core.Domain.Model.Transaction.VoucherEntryRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Transaction
{
    public class VoucherEntryRepository : IVoucherEntryRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public VoucherEntryRepository(IDbConnectionString dbConnectionString) => _dbConnectionString = dbConnectionString;

        public async Task<int> AddVoucherEntry(VoucherEntryAggregate voucherEntry)
        {
            int VoucherEntryId = 0;
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();

                    dynamicParams.Add("VoucherDate", voucherEntry.VoucherDate);
                    dynamicParams.Add("VoucherTypeId", voucherEntry.VoucherTypeId);
                    dynamicParams.Add("refNo", voucherEntry.refNo);
                    dynamicParams.Add("bookingNo", voucherEntry.bookingNo);
                    dynamicParams.Add("ChequeNo", voucherEntry.ChequeNo);
                    dynamicParams.Add("ChequeDate", voucherEntry.ChequeDate);
                    dynamicParams.Add("BranchId", voucherEntry.BranchId);
                    dynamicParams.Add("Narration", voucherEntry.Narration);
                    dynamicParams.Add("InFavour", voucherEntry.InFavour);
                    dynamicParams.Add("Remarks", voucherEntry.Remarks);
                    dynamicParams.Add("CreatedBy", voucherEntry.CreatedBy);
                    dynamicParams.Add("FinanceApprovalId", voucherEntry.FinanceApprovalId);
                    dynamicParams.Add("FinanceApprovalDate", voucherEntry.FinanceApprovalDate);
                    dynamicParams.Add("LoginBranchId", voucherEntry.LoginBranchId);
                    dynamicParams.Add("StatusId", voucherEntry.StatusId);
                    dynamicParams.Add("FinancialYear", voucherEntry.FinancialYear);
                    dynamicParams.Add("RefVoucherCode", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                    dynamicParams.Add("VoucherEntryId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddVoucherEntryMaster, dynamicParams, commandType: CommandType.StoredProcedure);

                    var VoucherCode = dynamicParams.Get<string>("RefVoucherCode");
                    VoucherEntryId = dynamicParams.Get<int>("VoucherEntryId");

                    if (!string.IsNullOrEmpty(VoucherCode) && VoucherEntryId != 0)
                    {
                        foreach (var voucherEntryDetail in voucherEntry.VoucherEntryDetails)
                        {
                            var voucherEntryItemParams = new DynamicParameters();
                            voucherEntryItemParams.Add("VoucherEntryId", VoucherEntryId);
                            voucherEntryItemParams.Add("VoucherCode", VoucherCode);
                            voucherEntryItemParams.Add("LedgerId", voucherEntryDetail.LedgerId);
                            voucherEntryItemParams.Add("AccountType", voucherEntryDetail.AccountType);
                            voucherEntryItemParams.Add("Amount", voucherEntryDetail.Amount);
                            voucherEntryItemParams.Add("FinanceApprovalId", voucherEntryDetail.FinanceApprovalId);
                            voucherEntryItemParams.Add("FinanceApprovalDate", voucherEntryDetail.FinanceApprovalDate);
                            voucherEntryItemParams.Add("StatusId", voucherEntryDetail.StatusId);
                            voucherEntryItemParams.Add("CreatedBy", voucherEntry.CreatedBy);
                            voucherEntryItemParams.Add("VoucherDetailId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            
                            await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddVoucherEntryDetails, voucherEntryItemParams, commandType: CommandType.StoredProcedure);
                            var VoucherDetailId = voucherEntryItemParams.Get<int>("VoucherDetailId");
                            
                            if (voucherEntryDetail.VoucherCostTransaction != null && voucherEntryDetail.VoucherCostTransaction.Count > 0)
                            {
                                foreach (var voucherCostTransaction in voucherEntryDetail.VoucherCostTransaction)
                                {
                                    var voucherCostParam = new DynamicParameters();
                                    voucherCostParam.Add("VoucherEntryId", VoucherEntryId);
                                    voucherCostParam.Add("VoucherDetailId", VoucherDetailId);
                                    voucherCostParam.Add("CostCenterId", voucherCostTransaction.CostCenterId);
                                    voucherCostParam.Add("AccountType", voucherCostTransaction.AccountType);
                                    voucherCostParam.Add("Amount", voucherCostTransaction.Amount);
                                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_VoucherCostTransaction, voucherCostParam, commandType: CommandType.StoredProcedure);
                                }
                            }
                        }
                    }
                    return VoucherEntryId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateVoucherEntry(VoucherEntryAggregate voucherEntry)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();

                    //dynamicParams.Add("VoucherDate", voucherEntry.VoucherDate);
                    dynamicParams.Add("VoucherTypeId", voucherEntry.VoucherTypeId);
                    dynamicParams.Add("VoucherCode", voucherEntry.VoucherCode);
                    dynamicParams.Add("refNo", voucherEntry.refNo);
                    dynamicParams.Add("bookingNo", voucherEntry.bookingNo);
                    dynamicParams.Add("ChequeNo", voucherEntry.ChequeNo);
                    dynamicParams.Add("ChequeDate", voucherEntry.ChequeDate);
                    dynamicParams.Add("BranchId", voucherEntry.BranchId);
                    dynamicParams.Add("Narration", voucherEntry.Narration);
                    dynamicParams.Add("InFavour", voucherEntry.InFavour);
                    dynamicParams.Add("Remarks", voucherEntry.Remarks);
                    dynamicParams.Add("ModifiedBy", voucherEntry.ModifiedBy);
                    dynamicParams.Add("FinanceApprovalId", voucherEntry.FinanceApprovalId);
                    dynamicParams.Add("FinanceApprovalDate", voucherEntry.FinanceApprovalDate);
                    dynamicParams.Add("LoginBranchId", voucherEntry.LoginBranchId);
                    dynamicParams.Add("StatusId", voucherEntry.StatusId);
                    dynamicParams.Add("FinancialYear", voucherEntry.FinancialYear);
                    dynamicParams.Add("Id", voucherEntry.Id);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));
                    
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_VoucherEntryMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                    
                    foreach (var voucherEntryDetail in voucherEntry.VoucherEntryDetails)
                    {
                        var voucherEntryItemParams = new DynamicParameters();
                        voucherEntryItemParams.Add("VoucherEntryId", voucherEntry.Id);
                        voucherEntryItemParams.Add("VoucherCode", voucherEntry.VoucherCode);
                        voucherEntryItemParams.Add("LedgerId", voucherEntryDetail.LedgerId);
                        voucherEntryItemParams.Add("AccountType", voucherEntryDetail.AccountType);
                        voucherEntryItemParams.Add("Amount", voucherEntryDetail.Amount);
                        voucherEntryItemParams.Add("FinanceApprovalId", voucherEntryDetail.FinanceApprovalId);
                        voucherEntryItemParams.Add("FinanceApprovalDate", voucherEntryDetail.FinanceApprovalDate);
                        voucherEntryItemParams.Add("StatusId", voucherEntryDetail.StatusId);
                        voucherEntryItemParams.Add("CreatedBy", voucherEntry.CreatedBy);
                        voucherEntryItemParams.Add("VoucherDetailId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                        
                        await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddVoucherEntryDetails, voucherEntryItemParams, commandType: CommandType.StoredProcedure);
                        
                        var VoucherDetailId = voucherEntryItemParams.Get<int>("VoucherDetailId");
                        
                        if (voucherEntryDetail.VoucherCostTransaction != null && voucherEntryDetail.VoucherCostTransaction.Count > 0)
                        {
                            foreach (var voucherCostTransaction in voucherEntryDetail.VoucherCostTransaction)
                            {
                                var voucherCostParam = new DynamicParameters();
                                voucherCostParam.Add("VoucherEntryId", voucherEntry.Id);
                                voucherCostParam.Add("VoucherDetailId", VoucherDetailId);
                                voucherCostParam.Add("CostCenterId", voucherCostTransaction.CostCenterId);
                                voucherCostParam.Add("AccountType", voucherCostTransaction.AccountType);
                                voucherCostParam.Add("Amount", voucherCostTransaction.Amount);
                                
                                await connection.ExecuteAsync(SqlConstants.Transaction.SP_VoucherCostTransaction, voucherCostParam, commandType: CommandType.StoredProcedure);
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
    }
}
