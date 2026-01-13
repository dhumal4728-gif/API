using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.BranchStockRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class BranchStockRepository : IBranchStockRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public BranchStockRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task Add(BranchStockAggregate branchStock)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dbParams = new DynamicParameters();
                    dbParams.Add("BranchId", branchStock.BranchId);
                    dbParams.Add("CategoryId ", branchStock.CategoryId);
                    dbParams.Add("SubCategoryId", branchStock.SubCategoryId);
                    dbParams.Add("ItemId", branchStock.ItemId);
                    dbParams.Add("BranchStock", branchStock.BranchStock);
                    dbParams.Add("OpeningStock", branchStock.OpeningStock);
                    dbParams.Add("CreatedBy", branchStock.CreatedBy);
                    dbParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert));

                    await connection.ExecuteAsync(SqlConstants.Branch.SP_BranchStockMaster, dbParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update(BranchStockAggregate branchStock)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dbParams = new DynamicParameters();
                    dbParams.Add("Id ", branchStock.Id);
                    dbParams.Add("CategoryId ", branchStock.CategoryId);
                    dbParams.Add("SubCategoryId", branchStock.SubCategoryId);
                    dbParams.Add("ItemId", branchStock.ItemId);
                    dbParams.Add("BranchStock", branchStock.BranchStock);
                    dbParams.Add("OpeningStock", branchStock.OpeningStock);
                    dbParams.Add("ModifiedBy", branchStock.ModifiedBy);
                    dbParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Update));

                    await connection.ExecuteAsync(SqlConstants.Branch.SP_BranchStockMaster, dbParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetBranchStockById(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branchStock = await connection.QueryAsync<dynamic>(SqlConstants.Branch.SP_BranchStockMaster,
                                      new
                                      {
                                          mode = EnumHelper.GetEnumDescription(SqlMode.Select),
                                          Id = id
                                      }, commandType: CommandType.StoredProcedure);

                    return branchStock?.FirstOrDefault();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetPagedBranchStockList(Pagination pagination)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var branches = await connection.QueryAsync<dynamic>(SqlConstants.Branch.SP_BranchStockMaster, new
                    {
                        FinancialYear = pagination.FinancialYear,
                        BranchId = pagination.LoginBranchId,
                        SearchText = pagination.SearchText,
                        SortDirection = pagination.SortDirection,
                        SortProperty = pagination.SortProperty,
                        CurrentPage = pagination.CurrentPage,
                        PerPage = pagination.PerPage,
                        Mode = "paging",
                        CreatedBy = pagination.CreatedBy
                    }, commandType: CommandType.StoredProcedure);

                     
                    return branches;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
