using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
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
    public class UserBranchAssignRepository : IUserBranchAssignRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public UserBranchAssignRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(UserBranchAssignAggregate model)
        {
            try
            {
                var dynamicsParams = new DynamicParameters();
                dynamicsParams.Add("LoginId", model.LoginId);
                dynamicsParams.Add("BranchId", model.BranchId);
                dynamicsParams.Add("BranchCode", model.BranchCode);
                dynamicsParams.Add("CreatedBy", model.CreatedBy);
                dynamicsParams.Add("IsActive", model.IsActive);
                dynamicsParams.Add("mode", nameof(SqlMode.Insert));

                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.AcessClass.SP_UserLoginBranchAcess, dynamicsParams, commandType: CommandType.StoredProcedure);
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
                    var userBranch = await connection.QueryAsync<dynamic>(SqlConstants.AcessClass.SP_UserLoginBranchAcess, new
                    {
                        mode = nameof(SqlMode.Select),
                        Id = id
                    }, commandType: CommandType.StoredProcedure);

                    return userBranch.FirstOrDefault();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }


        public async Task<IEnumerable<dynamic>> GetAll()
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                var userBranchList = await connection.QueryAsync<dynamic>(SqlConstants.AcessClass.SP_UserLoginBranchAcess, new
                {
                    mode = nameof(SqlMode.All)
                }, commandType: CommandType.StoredProcedure);

                return userBranchList;
            }
        }

        public async Task<IEnumerable<dynamic>> Paging(Pagination pagination)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                return await connection.QueryAsync<dynamic>(SqlConstants.AcessClass.SP_UserLoginBranchAcess, new
                {
                    mode = "paging",
                    //pagination.PageNumber,
                    //pagination.RowsPerPage,
                    pagination.SearchText,
                    pagination.SortDirection,
                    pagination.SortProperty
                }, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task Remove(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.AcessClass.SP_UserLoginBranchAcess, new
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

        public async Task Update(UserBranchAssignAggregate model)
        {
            try
            {
                var dynamicsParams = new DynamicParameters();
                dynamicsParams.Add("LoginId", model.LoginId);
                dynamicsParams.Add("BranchId", model.BranchId);
                dynamicsParams.Add("BranchCode", model.BranchCode);
                dynamicsParams.Add("ModifiedBy", model.ModifiedBy);
                dynamicsParams.Add("IsActive", model.IsActive);
                dynamicsParams.Add("Id", model.Id);
                dynamicsParams.Add("mode", nameof(SqlMode.Update));

                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.AcessClass.SP_UserLoginBranchAcess, dynamicsParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
