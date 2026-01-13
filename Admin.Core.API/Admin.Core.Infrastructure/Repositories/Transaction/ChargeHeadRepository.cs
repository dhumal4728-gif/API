using Admin.Core.Domain.Model.Transaction.ChargeHeadRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Transaction
{
    public class ChargeHeadRepository : IChargeHeadRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public ChargeHeadRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }
        public async Task AddChargeHead(ChargeHeadAggregate model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("ChargeHead", model.ChargeHead);
                    param.Add("SubGroup3Id", model.SubGroup3Id);
                    param.Add("LedgerId", model.LedgerId);
                    param.Add("IsForBranch", model.IsForBranch);
                    param.Add("IsForHO", model.IsForHO);
                    param.Add("CategoryId", model.CategoryId);
                    param.Add("IsEntryRestrictedMonthly", model.IsEntryRestrictedMonthly);
                    param.Add("IsActive", model.IsActive); 
                    param.Add("mode", nameof(SqlMode.Insert));
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddChargeHeadMaster, param, commandType: CommandType.StoredProcedure);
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
                    var chargehead = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_AddChargeHeadMaster,
                                    new
                                    {
                                        mode = nameof(SqlMode.Select),
                                        Id = id
                                    }, commandType: CommandType.StoredProcedure);

                    return chargehead.FirstOrDefault();
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateChargeHead(ChargeHeadAggregate model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("ChargeHead", model.ChargeHead);
                    param.Add("SubGroup3Id", model.SubGroup3Id);
                    param.Add("LedgerId", model.LedgerId);
                    param.Add("IsForBranch", model.IsForBranch);
                    param.Add("IsForHO", model.IsForHO);
                    param.Add("CategoryId", model.CategoryId);
                    param.Add("IsEntryRestrictedMonthly", model.IsEntryRestrictedMonthly);
                    param.Add("IsActive", model.IsActive);
                    param.Add("mode", nameof(SqlMode.Update));
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddChargeHeadMaster, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
