using Admin.Core.Domain.Model.Transaction.AccountEffectRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Transaction
{
    public class AccountEffectRepository : IAccountEffectRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public AccountEffectRepository(IDbConnectionString dbConnectionString) => _dbConnectionString = dbConnectionString;

        public async Task AddAccountEffect(List<AccountEffectAggregate> accountEffectList)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    foreach (var accountEffect in accountEffectList)
                    {

                        var dynamicParams = new DynamicParameters();

                        dynamicParams.Add("DocumentName", accountEffect.DocumentName);
                        dynamicParams.Add("DocumentId", accountEffect.DocumentId);
                        dynamicParams.Add("DocumentNo", accountEffect.DocumentNo);
                        dynamicParams.Add("DocumentDate", accountEffect.DocumentDate);
                        dynamicParams.Add("SubDocumentNo", accountEffect.SubDocumentNo);
                        dynamicParams.Add("BranchId", accountEffect.BranchId);
                        dynamicParams.Add("VoucherType", accountEffect.VoucherType);
                        dynamicParams.Add("PaymentMode", accountEffect.PaymentMode);
                        dynamicParams.Add("LedgerId", accountEffect.LedgerId);
                        dynamicParams.Add("LedgerCode", accountEffect.LedgerCode);
                        dynamicParams.Add("MainGroupId", accountEffect.MainGroupId);
                        dynamicParams.Add("Subgroup1Id", accountEffect.Subgroup1Id);
                        dynamicParams.Add("Subgroup2Id", accountEffect.Subgroup2Id);
                        dynamicParams.Add("Subgroup3Id", accountEffect.Subgroup3Id);
                        dynamicParams.Add("PartyCode", accountEffect.PartyCode);
                        dynamicParams.Add("AccountType", accountEffect.AccountType);
                        dynamicParams.Add("DebitAmount", accountEffect.DebitAmount);
                        dynamicParams.Add("CreditAmount", accountEffect.CreditAmount);
                        dynamicParams.Add("Remark", accountEffect.Remark);
                        dynamicParams.Add("Narration", accountEffect.Narration);
                        dynamicParams.Add("ChequeNo", accountEffect.ChequeNo);
                        dynamicParams.Add("ChequeDate", accountEffect.ChequeDate);
                        dynamicParams.Add("ChequeAmount", accountEffect.ChequeAmount);
                        dynamicParams.Add("Reason", accountEffect.Reason);
                        dynamicParams.Add("MultipleCostCenterApply", accountEffect.MultipleCostCenterApply);
                        dynamicParams.Add("InFavour", accountEffect.InFavour);
                        dynamicParams.Add("FinYear", accountEffect.FinYear);
                        dynamicParams.Add("CreatedBy", accountEffect.CreatedBy);
                        dynamicParams.Add("WebTransVoucherId", accountEffect.WebTransVoucherId);
                        await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddAccountEffect, dynamicParams, commandType: CommandType.StoredProcedure);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }



        public async Task<List<AccountEffectAggregate>> GetAllTransactionDetails(int transactionId, string documentType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("transactionId", transactionId);
                    dynamicParams.Add("mode", documentType);
                    var transactionDetails = await connection.QueryAsync<AccountEffectAggregate>(SqlConstants.Transaction.SP_AccountEffectMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                    return transactionDetails.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
