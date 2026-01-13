using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.BranchRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class BranchRepository : IBranchRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public BranchRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(BranchAggregate user)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("Name", user.Name);
                    dynamicParams.Add("Code", user.Code);
                    dynamicParams.Add("PinCode", user.PinCode);
                    dynamicParams.Add("Type", user.Type);
                    dynamicParams.Add("StateId", user.StateId);
                    dynamicParams.Add("DistrictId", user.DistrictId);
                    dynamicParams.Add("CityId", user.CityId);
                    dynamicParams.Add("CityGrade", user.CityGrade);
                    dynamicParams.Add("AreaId", user.AreaId);
                    dynamicParams.Add("RegionId", user.RegionId);
                    dynamicParams.Add("PinCode", user.PinCode);
                    dynamicParams.Add("Address", user.Address);
                    dynamicParams.Add("Contact", user.Contact);
                    dynamicParams.Add("Mobile", user.Mobile);
                    dynamicParams.Add("Email", user.Email);
                    dynamicParams.Add("IsActive", user.IsActive);
                    dynamicParams.Add("LinkLedger", user.LinkLedger);
                    dynamicParams.Add("LCLLedger", user.LCLLedger);
                    dynamicParams.Add("CarrierLedger", user.CarrierLedger);
                    dynamicParams.Add("CreatedBy", user.CreatedBy);
                    dynamicParams.Add("ModifiedBy", user.ModifiedBy);
                    dynamicParams.Add("GcBookingLimit", user.GcBookingLimit);
                    dynamicParams.Add("IsHub", user.IsHub);
                    dynamicParams.Add("IsLogistics", user.IsLogistics);
                    dynamicParams.Add("IsRegionalBranch", user.IsRegionalBranch);
                    dynamicParams.Add("IsDivisionalBranch", user.IsDivisionalBranch);
                    dynamicParams.Add("WeeklyOffDayName", user.WeeklyOffDayName);
                    dynamicParams.Add("PinCode", user.PinCode);
                    dynamicParams.Add("CostCenterId", user.CostCenterId);
                    dynamicParams.Add("IsArea", user.IsArea);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));

                    await connection.ExecuteAsync(SqlConstants.Branch.SP_BranchMaster, dynamicParams, commandType: CommandType.StoredProcedure);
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
                    await connection.ExecuteAsync(SqlConstants.Branch.SP_BranchMaster, new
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

        public async Task<dynamic> Get(int id, CancellationToken cancellationToken = default(CancellationToken))
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branches = await connection.QueryAsync<dynamic>(new CommandDefinition(SqlConstants.Branch.SP_BranchMaster, new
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

        public async Task<IEnumerable<dynamic>> GetAll(CancellationToken cancellationToken = default(CancellationToken))
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branches = await connection.QueryAsync<dynamic>(new CommandDefinition(SqlConstants.Branch.SP_BranchMaster, new
                    {
                        mode = nameof(SqlMode.All)
                    }, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));

                    return branches;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update(BranchAggregate user)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("Name", user.Name);
                    dynamicParams.Add("Code", user.Code);
                    dynamicParams.Add("Type", user.Type);
                    dynamicParams.Add("StateId", user.StateId);
                    dynamicParams.Add("AreaId", user.AreaId);
                    dynamicParams.Add("RegionId", user.RegionId);
                    dynamicParams.Add("DistrictId", user.DistrictId);
                    dynamicParams.Add("CityId", user.CityId);
                    dynamicParams.Add("CityGrade", user.CityGrade);
                    dynamicParams.Add("Address", user.Address);
                    dynamicParams.Add("Contact", user.Contact);
                    dynamicParams.Add("Mobile", user.Mobile);
                    dynamicParams.Add("Email", user.Email);
                    dynamicParams.Add("LinkLedger", user.LinkLedger);
                    dynamicParams.Add("LCLLedger", user.LCLLedger);
                    dynamicParams.Add("CarrierLedger", user.CarrierLedger);
                    dynamicParams.Add("ModifiedBy", user.ModifiedBy);
                    dynamicParams.Add("Id", user.Id);
                    dynamicParams.Add("IsActive", user.IsActive);
                    dynamicParams.Add("IsHub", user.IsHub);
                    dynamicParams.Add("IsLogistics", user.IsLogistics);
                    dynamicParams.Add("IsRegionalBranch", user.IsRegionalBranch);
                    dynamicParams.Add("IsDivisionalBranch", user.IsDivisionalBranch);
                    dynamicParams.Add("GcBookingLimit", user.GcBookingLimit);
                    dynamicParams.Add("WeeklyOffDayName", user.WeeklyOffDayName);
                    dynamicParams.Add("PinCode", user.PinCode);
                    dynamicParams.Add("CostCenterId", user.CostCenterId);
                    dynamicParams.Add("IsArea", user.IsArea);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));

                    await connection.ExecuteAsync(SqlConstants.Branch.SP_BranchMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> PagingBranch(Pagination pagination)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var quotation = await connection.QueryMultipleAsync(SqlConstants.Branch.SP_BranchMaster,
                                    new
                                    {
                                        FinancialYear = pagination.FinancialYear,
                                        BranchId = pagination.LoginBranchId,
                                        SearchText = pagination.SearchText,
                                        SortDirection = pagination.SortDirection,
                                        SortProperty = pagination.SortProperty,
                                        CurrentPage = pagination.CurrentPage,
                                        PerPage = pagination.PerPage,
                                        Mode = "paging",
                                        // CreatedBy = 
                                    }, commandType: CommandType.StoredProcedure);

                    var first = quotation.ReadFirstOrDefault<dynamic>();
                    var total = first.Read();
                    var data = quotation.Read<dynamic>().ToList();

                    return data;

                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
