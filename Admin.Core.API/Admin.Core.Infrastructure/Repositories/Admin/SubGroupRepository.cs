using Admin.Core.Domain.Model.Admin.SubGroupRepository;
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
    public class SubGroupRepository : ISubGroupRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public SubGroupRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add<T>(T entity)
        {
            try
            {
                var dynamicParams = new DynamicParameters();

                if (entity is SubGroup1Aggregate)
                {
                    SubGroup1Aggregate subGroup1 = Convert.ChangeType(entity, typeof(T)) as SubGroup1Aggregate;
                    dynamicParams.Add("MainGroupId", subGroup1.MainGroupId);
                    dynamicParams.Add("GroupName", subGroup1.SubGroupName);
                    dynamicParams.Add("Description", subGroup1.Description);
                    dynamicParams.Add("CreatedBy", subGroup1.CreatedBy);
                    dynamicParams.Add("IsActive", subGroup1.IsActive);
                }
                else
                {
                    SubGroup2Aggregate subGroup2 = Convert.ChangeType(entity, typeof(T)) as SubGroup2Aggregate;
                    dynamicParams.Add("SubGroup1Id", subGroup2.SubGroup1Id);
                    dynamicParams.Add("GroupName", subGroup2.SubGroupName);
                    dynamicParams.Add("Description", subGroup2.Description);
                    dynamicParams.Add("CreatedBy", subGroup2.CreatedBy);
                    dynamicParams.Add("IsActive", subGroup2.IsActive);
                }

                dynamicParams.Add("mode", nameof(SqlMode.Insert));

                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(GetSpNameByGroupType(entity.GetType().Name), dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> Get<T>(int id, T groupType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(GetSpNameByGroupType(groupType), new { mode = nameof(SqlMode.Select), Id = id }, commandType: CommandType.StoredProcedure);
                    return result.FirstOrDefault();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetAll<T>(T groupType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(GetSpNameByGroupType(groupType), new { mode = nameof(SqlMode.All) }, commandType: CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Remove<T>(int id, T groupType, string modifiedBy)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(GetSpNameByGroupType(groupType), new { mode = nameof(SqlMode.Delete), Id = id, ModifiedBy = modifiedBy }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update<T>(T entity)
        {
            try
            {
                var dynamicParams = new DynamicParameters();

                if (entity is SubGroup1Aggregate)
                {
                    SubGroup1Aggregate subGroup1 = Convert.ChangeType(entity, typeof(T)) as SubGroup1Aggregate;
                    dynamicParams.Add("MainGroupId", subGroup1.MainGroupId);
                    dynamicParams.Add("GroupName", subGroup1.SubGroupName);
                    dynamicParams.Add("Description", subGroup1.Description);
                    dynamicParams.Add("ModifiedBy", subGroup1.ModifiedBy);
                    dynamicParams.Add("IsActive", subGroup1.IsActive);
                    dynamicParams.Add("Id", subGroup1.Id);
                }
                else
                {
                    SubGroup2Aggregate subGroup2 = Convert.ChangeType(entity, typeof(T)) as SubGroup2Aggregate;
                    dynamicParams.Add("SubGroup1Id", subGroup2.SubGroup1Id);
                    dynamicParams.Add("GroupName", subGroup2.SubGroupName);
                    dynamicParams.Add("Description", subGroup2.Description);
                    dynamicParams.Add("ModifiedBy", subGroup2.ModifiedBy);
                    dynamicParams.Add("IsActive", subGroup2.IsActive);
                    dynamicParams.Add("Id", subGroup2.Id);
                }
                dynamicParams.Add("mode", nameof(SqlMode.Update));

                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(GetSpNameByGroupType(entity.GetType().Name), dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private string GetSpNameByGroupType<T>(T entityType)
        {
            if (entityType is nameof(SubGroup1Aggregate))
                return SqlConstants.MainGroup.SP_SubGroup1Master;
            else if (entityType is nameof(SubGroup2Aggregate))
                return SqlConstants.MainGroup.SP_SubGroup2Master;
            else
                return string.Empty;
        }
    }
}
