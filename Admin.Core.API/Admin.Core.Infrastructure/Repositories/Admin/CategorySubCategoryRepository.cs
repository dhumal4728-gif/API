using Admin.Core.Domain.Model.Admin.CategoryRepository;
using Admin.Core.Domain.Model.Admin.SubCategoryRepository;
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
    public class CategorySubCategoryRepository : ICategorySubCategoryRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public CategorySubCategoryRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add<T>(T entity)
        {
            try
            {
                var dynamicParams = new DynamicParameters();
                string SP_Name = string.Empty;
                if (entity is CategoryAggregate)
                {
                    CategoryAggregate agg = Convert.ChangeType(entity, typeof(T)) as CategoryAggregate;

                    dynamicParams.Add("CategoryName", agg.CategoryName);
                    dynamicParams.Add("IsActive", agg.IsActive);
                    dynamicParams.Add("CreatedBy", agg.CreatedBy);
                    dynamicParams.Add("IsFranchiseeEligible", agg.IsFranchiseeEligible);
                    SP_Name = SqlConstants.Category.SP_CategoryMaster;
                }
                else
                {
                    SubCategoryAggregate agg = Convert.ChangeType(entity, typeof(T)) as SubCategoryAggregate;

                    dynamicParams.Add("SubCategoryName", agg.SubCategoryName);
                    dynamicParams.Add("CategoryId", agg.CategoryId);
                    dynamicParams.Add("Depreciation", agg.Depreciation);
                    dynamicParams.Add("DepreciationFrequency", agg.DepreciationFrequency);
                    dynamicParams.Add("IsActive", agg.IsActive);
                    dynamicParams.Add("CreatedBy", agg.CreatedBy);
                    dynamicParams.Add("IsFranchiseeEligible", agg.IsFranchiseeEligible);
                    SP_Name = SqlConstants.Category.SP_SubCategoryMaster;
                }

                dynamicParams.Add("mode", nameof(SqlMode.Insert));

                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SP_Name, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<T> Get<T>(int id, T entity, CancellationToken cancellationToken)
        {
            try
            {
                var dynamicParams = new DynamicParameters();
                string SP_Name = string.Empty;
                if (entity is CategoryAggregate)
                {
                    SP_Name = SqlConstants.Category.SP_CategoryMaster;
                }
                else
                {
                    SP_Name = SqlConstants.Category.SP_SubCategoryMaster;
                }
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<T>(new CommandDefinition(SP_Name, new
                    {
                        mode = nameof(SqlMode.Select),
                        Id = id
                    }, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
                    return result.FirstOrDefault();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<T>> GetAll<T>(T entity, CancellationToken cancellationToken)
        {
            try
            {
                var dynamicParams = new DynamicParameters();
                string SP_Name = string.Empty;
                if (entity is CategoryAggregate)
                {
                    SP_Name = SqlConstants.Category.SP_CategoryMaster;
                }
                else
                {
                    SP_Name = SqlConstants.Category.SP_SubCategoryMaster;
                }
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<T>(new CommandDefinition(SP_Name, new
                    {
                        mode = nameof(SqlMode.All)
                    }, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
                    return result.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Remove<T>(int id, T entity, string modifiedBy)
        {
            try
            {
                var dynamicParams = new DynamicParameters();
                string SP_Name = string.Empty;
                SP_Name = entity switch
                {
                    nameof(ItemRequestType.Category) => SqlConstants.Category.SP_CategoryMaster,
                    nameof(ItemRequestType.SubCategory) => SqlConstants.Category.SP_SubCategoryMaster,
                    _ => throw new NotImplementedException(),
                };
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SP_Name, new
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

        public async Task Update<T>(T entity)
        {
            try
            {
                var dynamicParams = new DynamicParameters();
                string SP_Name = string.Empty;
                if (entity is CategoryAggregate)
                {
                    CategoryAggregate agg = Convert.ChangeType(entity, typeof(T)) as CategoryAggregate;
                    dynamicParams.Add("CategoryName", agg.CategoryName);
                    dynamicParams.Add("IsActive", agg.IsActive);
                    dynamicParams.Add("ModifiedBy", agg.ModifiedBy);
                    dynamicParams.Add("IsFranchiseeEligible", agg.IsFranchiseeEligible);
                    dynamicParams.Add("Id", agg.Id);
                    SP_Name = SqlConstants.Category.SP_CategoryMaster;
                }
                else
                {
                    SubCategoryAggregate agg = Convert.ChangeType(entity, typeof(T)) as SubCategoryAggregate;
                    dynamicParams.Add("SubCategoryName", agg.SubCategoryName);
                    dynamicParams.Add("CategoryId", agg.CategoryId);
                    dynamicParams.Add("Depreciation", agg.Depreciation);
                    dynamicParams.Add("DepreciationFrequency", agg.DepreciationFrequency);
                    dynamicParams.Add("ModifiedBy", agg.ModifiedBy);
                    dynamicParams.Add("IsActive", agg.IsActive);
                    dynamicParams.Add("IsFranchiseeEligible", agg.IsFranchiseeEligible);
                    dynamicParams.Add("Id", agg.Id);
                    SP_Name = SqlConstants.Category.SP_SubCategoryMaster;
                }
                dynamicParams.Add("mode", nameof(SqlMode.Update));

                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SP_Name, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
