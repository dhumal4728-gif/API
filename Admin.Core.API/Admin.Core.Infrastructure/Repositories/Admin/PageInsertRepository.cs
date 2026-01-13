using Admin.Core.Domain.Model.Admin.PageInsertRepository;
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
    public class PageInsertRepository : IPageInsertRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public PageInsertRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(PageInsertAggregate aggregate)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();

                    dynamicParams.Add("Name", aggregate.Name);
                    dynamicParams.Add("ParentId", aggregate.ParentId);
                    dynamicParams.Add("MainParentId", aggregate.MainParentId);
                    dynamicParams.Add("Sequence", aggregate.Sequence);
                    dynamicParams.Add("URL", aggregate.URL);
                    dynamicParams.Add("LoginFlag", aggregate.LoginFlag);
                    dynamicParams.Add("LinkFlag", aggregate.LinkFlag);
                    dynamicParams.Add("MainMenuId", aggregate.MainMenuId);
                    dynamicParams.Add("MenuFlag", aggregate.MenuFlag);
                    dynamicParams.Add("IsActive", aggregate.IsActive);
                    dynamicParams.Add("CreatedBy", aggregate.CreatedBy);
                    dynamicParams.Add("IsForAdmin", aggregate.IsForAdmin);
                    dynamicParams.Add("IsForHR", aggregate.IsForHR);
                    dynamicParams.Add("IsForDvr", aggregate.IsForDvr);
                    dynamicParams.Add("IsForContainer", aggregate.IsForContainer);
                    dynamicParams.Add("IsForTruck", aggregate.IsForTruck);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));

                    await connection.ExecuteAsync(SqlConstants.Menu.SP_MenuDetails, dynamicParams, commandType: CommandType.StoredProcedure);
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
                    var result = await connection.QueryAsync<PageInsertAggregate>(SqlConstants.Menu.SP_MenuDetails, new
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
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Menu.SP_MenuDetails, new
                    {
                        mode = nameof(SqlMode.All)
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
                    await connection.ExecuteAsync(SqlConstants.Menu.SP_MenuDetails, new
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

        public async Task Update(PageInsertAggregate aggregate)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("Name", aggregate.Name);
                    dynamicParams.Add("ParentId", aggregate.ParentId);
                    dynamicParams.Add("MainParentId", aggregate.MainParentId);
                    dynamicParams.Add("Sequence", aggregate.Sequence);
                    dynamicParams.Add("URL", aggregate.URL);
                    dynamicParams.Add("LoginFlag", aggregate.LoginFlag);
                    dynamicParams.Add("LinkFlag", aggregate.LinkFlag);
                    dynamicParams.Add("MainMenuId", aggregate.MainMenuId);
                    dynamicParams.Add("MenuFlag", aggregate.MenuFlag);
                    dynamicParams.Add("IsActive", aggregate.IsActive);
                    dynamicParams.Add("ModifiedBy", aggregate.ModifiedBy);
                    dynamicParams.Add("Id", aggregate.Id);
                    dynamicParams.Add("IsForAdmin", aggregate.IsForAdmin);
                    dynamicParams.Add("IsForHR", aggregate.IsForHR);
                    dynamicParams.Add("IsForDvr", aggregate.IsForDvr);
                    dynamicParams.Add("IsForContainer", aggregate.IsForContainer);
                    dynamicParams.Add("IsForTruck", aggregate.IsForTruck);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));
                    
                    await connection.ExecuteAsync(SqlConstants.Menu.SP_MenuDetails, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
