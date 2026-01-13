using Admin.Core.Domain.Model.Transaction.BranchCostBudgetRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Transaction
{
    public class BranchCostBudgetRepository : IBranchCostBudgetRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public BranchCostBudgetRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task AddBranchCostBudget(BranchCostBudgetAggregate model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("BranchId", model.BranchId);
                    param.Add("BranchUserMasterId", model.BranchUserMasterId);
                    param.Add("ChargeHeadId", model.ChargeHeadId);
                    param.Add("BudgetAmount", model.BudgetAmount);
                    param.Add("BudgetYear", model.BudgetYear);
                    param.Add("BudgetMonth", model.BudgetMonth);
                    param.Add("CreatedBy", model.CreatedBy);
                    param.Add("mode", nameof(SqlMode.Insert));
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBranchCostBudgetMaster, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateBranchCostBudget(BranchCostBudgetAggregate model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("BranchId", model.BranchId);
                    param.Add("BranchUserMasterId", model.BranchUserMasterId);
                    param.Add("ChargeHeadId", model.ChargeHeadId);
                    param.Add("BudgetAmount", model.BudgetAmount);
                    param.Add("BudgetYear", model.BudgetYear);
                    param.Add("BudgetMonth", model.BudgetMonth);
                    param.Add("CreatedBy", model.CreatedBy);
                    param.Add("mode", nameof(SqlMode.Update));
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_AddBranchCostBudgetMaster, param, commandType: CommandType.StoredProcedure);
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
                    var budget = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_AddBranchCostBudgetMaster,
                                    new
                                    {
                                        mode = nameof(SqlMode.Select),
                                        Id = id
                                    }, commandType: CommandType.StoredProcedure);

                    return budget.FirstOrDefault();
                }

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
