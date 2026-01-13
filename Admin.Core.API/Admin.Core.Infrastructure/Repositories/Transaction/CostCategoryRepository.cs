using Admin.Core.Domain.Model.Transaction.CostCategoryRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Transaction
{
    public class CostCategoryRepository : ICostCategoryRepository
    {

        private readonly IDbConnectionString _dbConnectionString;

        public CostCategoryRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }
        public async Task AddCostCategory(CostCategoryAggregate model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("CostCategoryName", model.CostCategoryName);
                    param.Add("ContactId", model.ContactId);
                    param.Add("IsEmployeeWise", model.IsEmployeeWise);
                    param.Add("IsBranchWise", model.IsBranchWise);
                    param.Add("IsVehicleWise", model.IsVehicleWise);
                    param.Add("IsActive", model.IsActive);
                    param.Add("CreatedBy", model.CreatedBy);
                    param.Add("ModifiedBy", model.ModifiedBy);

                    param.Add("mode", nameof(SqlMode.Insert));
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_CostCategory, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


    }
}
