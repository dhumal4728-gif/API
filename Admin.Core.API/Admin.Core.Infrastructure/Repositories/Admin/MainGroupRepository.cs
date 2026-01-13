using Admin.Core.Domain.Model.Admin.MainGroupRepository;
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
    public class MainGroupRepository : IMainGroupRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public MainGroupRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(MainGroupAggregate aggregate)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("MainGroupName", aggregate.MainGroupName);
                    dynamicParams.Add("Description", aggregate.Description);
                    dynamicParams.Add("IsActive", aggregate.IsActive);
                    dynamicParams.Add("CreatedBy", aggregate.CreatedBy);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));

                    await connection.ExecuteAsync(SqlConstants.MainGroup.SP_MainGroupMaster, dynamicParams, commandType: CommandType.StoredProcedure);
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
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.MainGroup.SP_MainGroupMaster, new
                    {
                        mode = nameof(SqlMode.Select),
                        Id = id
                    }, commandType: CommandType.StoredProcedure);

                    return result.FirstOrDefault();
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
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.MainGroup.SP_MainGroupMaster, new
                    {
                        mode = nameof(SqlMode.All),
                    }, commandType: CommandType.StoredProcedure);

                    return result.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Remove(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.MainGroup.SP_MainGroupMaster, new
                    {
                        mode = nameof(SqlMode.Delete),
                        Id = id
                    }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update(MainGroupAggregate aggregate)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("MainGroupName", aggregate.MainGroupName);
                    dynamicParams.Add("Description", aggregate.Description);
                    dynamicParams.Add("IsActive", aggregate.IsActive);
                    dynamicParams.Add("ModifiedBy", aggregate.ModifiedBy);
                    dynamicParams.Add("Id", aggregate.Id);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));
                    
                    await connection.ExecuteAsync(SqlConstants.MainGroup.SP_MainGroupMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
