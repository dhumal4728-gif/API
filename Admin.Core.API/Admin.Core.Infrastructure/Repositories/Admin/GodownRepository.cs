using Admin.Core.Domain.Model.Admin.GodownRepository;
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
    public class GodownRepository : IGodownRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public GodownRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(GodownAggregate godown)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("GodownType", godown.GodownType);
                    dynamicParams.Add("CategoryId", godown.CategoryId);
                    dynamicParams.Add("SubCategoryId", godown.SubCategoryId);
                    dynamicParams.Add("ItemId", godown.ItemId);
                    dynamicParams.Add("ItemQty", godown.ItemQty);
                    dynamicParams.Add("OpeningStock", godown.OpeningStock);
                    dynamicParams.Add("CreatedBy", godown.CreatedBy);
                    dynamicParams.Add("ModifiedBy", godown.ModifiedBy);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));
                    
                    await connection.ExecuteAsync(SqlConstants.Godown.SP_GodownMaster, dynamicParams, commandType: CommandType.StoredProcedure);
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
                    var branches = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_GodownMaster,
                                    new
                                    {
                                        mode = nameof(SqlMode.Select),
                                        Id = id
                                    }, commandType: CommandType.StoredProcedure);

                    return branches.FirstOrDefault();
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
                    var godowns = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_GodownMaster,
                                    new
                                    {
                                        mode = nameof(SqlMode.All)
                                    }, commandType: CommandType.StoredProcedure);
                    return godowns;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update(GodownAggregate godown)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("GodownType", godown.GodownType);
                    dynamicParams.Add("CategoryId", godown.CategoryId);
                    dynamicParams.Add("SubCategoryId", godown.SubCategoryId);
                    dynamicParams.Add("ItemId", godown.ItemId);
                    dynamicParams.Add("ItemQty", godown.ItemQty);
                    dynamicParams.Add("OpeningStock", godown.OpeningStock);
                    dynamicParams.Add("ModifiedBy", godown.ModifiedBy);
                    dynamicParams.Add("Id", godown.Id);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));
                    
                    await connection.ExecuteAsync(SqlConstants.Godown.SP_GodownMaster, dynamicParams, commandType: CommandType.StoredProcedure);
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
                    await connection.ExecuteAsync(SqlConstants.Godown.SP_GodownMaster, new { mode = nameof(SqlMode.Delete), Id = id }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetPagedGodownList(int displayStart, int displayLength, int sortCol, string sortDir, string search)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_GodownMaster,
                                    new
                                    {
                                        mode = "paging",
                                        DisplayLength = displayLength,
                                        DisplayStart = displayStart,
                                        SortCol = sortCol,
                                        SortDir = sortDir,
                                        Search = search

                                    }, commandType: CommandType.StoredProcedure);

                    return godownList;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
