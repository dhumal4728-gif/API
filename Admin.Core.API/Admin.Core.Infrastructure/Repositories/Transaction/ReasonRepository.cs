using Admin.Core.Domain.Model.Transaction.ReasonRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Transaction
{
    public class ReasonRepository: IReasonRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public ReasonRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }
        public async Task AddReason(ReasonAggregate model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("Reason", model.Reason);
                    param.Add("ChargeHeadId", model.ChargeHeadId);
                    param.Add("IsActive", model.IsActive);
                    param.Add("mode", nameof(SqlMode.Insert));
                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_ReasonMaster, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
