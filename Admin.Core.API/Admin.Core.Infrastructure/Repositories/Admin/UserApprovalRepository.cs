using Admin.Core.Domain.Model.Admin.UserApprovalRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class UserApprovalRepository : IUserApprovalRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public UserApprovalRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(UserApprovalAggregate userApproval)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("CategoryId", userApproval.CategoryId);
                    dynamicParams.Add("BranchId", userApproval.BranchId);
                    dynamicParams.Add("ApprovalOfficerId", userApproval.ApprovalOfficerId);
                    dynamicParams.Add("AdminApprovalId", userApproval.AdminApprovalId);
                    dynamicParams.Add("IsActive", userApproval.IsActive);
                    dynamicParams.Add("CreatedBy", userApproval.CreatedBy);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));

                    await connection.ExecuteAsync(SqlConstants.UserApproval.SP_ApprovalMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update(UserApprovalAggregate userApproval)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("CategoryId", userApproval.CategoryId);
                    dynamicParams.Add("BranchId", userApproval.BranchId);
                    dynamicParams.Add("ApprovalOfficerId", userApproval.ApprovalOfficerId);
                    dynamicParams.Add("AdminApprovalId", userApproval.AdminApprovalId);
                    dynamicParams.Add("IsActive", userApproval.IsActive);
                    dynamicParams.Add("ModifiedBy", userApproval.ModifiedBy);
                    dynamicParams.Add("Id", userApproval.Id);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));

                    await connection.ExecuteAsync(SqlConstants.UserApproval.SP_ApprovalMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> Get(int id, int branchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.UserApproval.SP_ApprovalMaster, new
                    {
                        mode = nameof(SqlMode.Select),
                        Id = id,
                        BranchId = branchId
                    }, commandType: CommandType.StoredProcedure);

                    return result.FirstOrDefault();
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
                    await connection.ExecuteAsync(SqlConstants.UserApproval.SP_ApprovalMaster, new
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
    }
}
