using Admin.Core.Domain.Model.Admin.AreaRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class AreaRepository : IAreaRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public AreaRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(AreaAggregate area)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("AreaName", area.AreaName);
                    dynamicParams.Add("DistrictId", area.DistrictId);
                    dynamicParams.Add("GmCode", area.GmCode);
                    dynamicParams.Add("ClusterCode", area.ClusterCode);
                    dynamicParams.Add("AsmCode", area.AsmCode);
                    dynamicParams.Add("RegionId", area.RegionId);
                    dynamicParams.Add("IsLCL", area.IsLCL);
                    dynamicParams.Add("CreatedBy", area.CreatedBy);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));

                    await connection.ExecuteAsync(SqlConstants.Area.SP_AreaMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> Get(int id, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branches = await connection.QueryAsync<dynamic>(new CommandDefinition(SqlConstants.Area.SP_AreaMaster, new
                    {
                        mode = nameof(SqlMode.Select),
                        Id = id
                    }, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                    return branches.FirstOrDefault();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetAll(CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branches = await connection.QueryAsync<dynamic>(new CommandDefinition(SqlConstants.Area.SP_AreaMaster, new
                    {
                        mode = nameof(SqlMode.All),
                    }, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
                    return branches;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetDesignationItemlist(CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branches = await connection.QueryAsync<dynamic>(new CommandDefinition(SqlConstants.Item.SP_DesignationRoleMappingMaster, new
                    {
                        mode = nameof(SqlMode.All),
                    }, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
                    return branches;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Remove(int id, string modifiedBy)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Area.SP_AreaMaster, new
                    {
                        mode = nameof(SqlMode.Delete),
                        Id = id,
                        ModifiedBy = modifiedBy
                    }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update(AreaAggregate area)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("AreaName", area.AreaName);
                    dynamicParams.Add("DistrictId", area.DistrictId);
                    dynamicParams.Add("GmCode", area.GmCode);
                    dynamicParams.Add("ClusterCode", area.ClusterCode);
                    dynamicParams.Add("AsmCode", area.AsmCode);
                    //dynamicParams.Add("RegionId", area.RegionId);
                    //   dynamicParams.Add("IsLCL", area.IsLCL);
                    dynamicParams.Add("Id", area.Id);

                    dynamicParams.Add("mode", nameof(SqlMode.Update));

                    await connection.ExecuteAsync(SqlConstants.Area.SP_AreaMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        } 
    }


}
