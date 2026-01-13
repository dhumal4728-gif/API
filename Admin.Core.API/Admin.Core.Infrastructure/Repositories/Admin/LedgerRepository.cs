using Admin.Core.Domain.Model.Admin.LedgerRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class LedgerRepository : ILedgerRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public LedgerRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(LedgerAggregate ledger)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("LedgerName", ledger.LedgerName);
                    dynamicParams.Add("LedgerCode", ledger.LedgerCode);
                    dynamicParams.Add("MainGroupId", ledger.MainGroupId);
                    dynamicParams.Add("SubGroup1Id", ledger.SubGroup1Id);
                    dynamicParams.Add("SubGroup2Id", ledger.SubGroup2Id);
                    dynamicParams.Add("SubGroup3Id", ledger.SubGroup3Id);
                    dynamicParams.Add("EmailId", ledger.EmailId);
                    dynamicParams.Add("AcountType", ledger.AcountType);
                    dynamicParams.Add("OpeningBalance", ledger.OpeningBalance);
                    dynamicParams.Add("CreatedBy", ledger.CreatedBy);
                    dynamicParams.Add("IsActive", ledger.IsActive);
                    dynamicParams.Add("CostCategoryId", ledger.CostCategoryId);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));

                    await connection.ExecuteAsync(SqlConstants.Legder.SP_LedgerMaster, dynamicParams, commandType: CommandType.StoredProcedure);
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
                    await connection.ExecuteAsync(SqlConstants.Legder.SP_LedgerMaster, new { mode = nameof(SqlMode.Delete), Id = id }, commandType: CommandType.StoredProcedure);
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
                    var ledger = await connection.QueryAsync<dynamic>(SqlConstants.Legder.SP_LedgerMaster,
                                    new
                                    {
                                        mode = nameof(SqlMode.Select),
                                        Id = id
                                    }, commandType: CommandType.StoredProcedure);
                    
                    return ledger.FirstOrDefault();
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetAll()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var ledgers = await connection.QueryAsync<dynamic>(SqlConstants.Legder.SP_LedgerMaster,
                                    new
                                    {
                                        mode = nameof(SqlMode.All)
                                    }, commandType: CommandType.StoredProcedure);
                    return ledgers;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }        

        public async Task Update(LedgerAggregate ledger)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("LedgerName", ledger.LedgerName);
                    dynamicParams.Add("MainGroupId", ledger.MainGroupId);
                    dynamicParams.Add("SubGroup1Id", ledger.SubGroup1Id);
                    dynamicParams.Add("SubGroup2Id", ledger.SubGroup2Id);
                    dynamicParams.Add("SubGroup3Id", ledger.SubGroup3Id);
                    dynamicParams.Add("EmailId", ledger.EmailId);
                    dynamicParams.Add("AcountType", ledger.AcountType);
                    dynamicParams.Add("OpeningBalance", ledger.OpeningBalance);
                    dynamicParams.Add("ModifiedBy", ledger.ModifiedBy);
                    dynamicParams.Add("IsActive", ledger.IsActive);
                    dynamicParams.Add("CostCategoryId", ledger.CostCategoryId);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));
                    dynamicParams.Add("Id", ledger.Id);
                    
                    await connection.ExecuteAsync(SqlConstants.Legder.SP_LedgerMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
