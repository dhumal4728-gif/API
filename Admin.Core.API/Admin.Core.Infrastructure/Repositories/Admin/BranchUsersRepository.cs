using Admin.Core.Domain.Model.Admin.BranchUsersRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class BranchUsersRepository : IBranchUsersRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public BranchUsersRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task AddBranchUser(BranchUsersAggregate user)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("BranchId", user.BranchId);
                    dynamicParams.Add("BranchInchargeId", user.BranchInchargeId);
                    dynamicParams.Add("ClusterId", user.ClusterId);
                    dynamicParams.Add("GmId", user.GmId);
                    dynamicParams.Add("RsmId", user.RsmId);
                    dynamicParams.Add("AsmId", user.AsmId);
                    dynamicParams.Add("CreatedBy", user.CreatedBy);
                    dynamicParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert));

                    await connection.ExecuteAsync(SqlConstants.Branch.SP_BranchUsersMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task DeleteBranchUser(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Branch.SP_BranchUsersMaster, new { mode = EnumHelper.GetEnumDescription(SqlMode.Delete), Id = id }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetBranchUserById(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branchUsers = await connection.QueryAsync<dynamic>(SqlConstants.Branch.SP_BranchUsersMaster,
                                    new
                                    {
                                        mode = EnumHelper.GetEnumDescription(SqlMode.Select),
                                        Id = id
                                    }, commandType: CommandType.StoredProcedure);
                    return branchUsers.FirstOrDefault();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateBranchUser(BranchUsersAggregate user)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("BranchId", user.BranchId);
                    dynamicParams.Add("BranchInchargeId", user.BranchInchargeId);
                    dynamicParams.Add("ClusterId", user.ClusterId);
                    dynamicParams.Add("GmId", user.GmId);
                    dynamicParams.Add("AsmId", user.AsmId);
                    dynamicParams.Add("RsmId", user.RsmId);
                    dynamicParams.Add("CreatedBy", user.ModifiedBy);
                    dynamicParams.Add("IsActive", user.IsActive);
                    dynamicParams.Add("Id", user.Id);
                    dynamicParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Update));

                    await connection.ExecuteAsync(SqlConstants.Branch.SP_BranchUsersMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetAllBranchUsers()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branchUsers = await connection.QueryAsync<dynamic>(SqlConstants.Branch.SP_BranchUsersMaster,
                                    new
                                    {
                                        mode = EnumHelper.GetEnumDescription(SqlMode.All)
                                    }, commandType: CommandType.StoredProcedure);
                    return branchUsers;

                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
