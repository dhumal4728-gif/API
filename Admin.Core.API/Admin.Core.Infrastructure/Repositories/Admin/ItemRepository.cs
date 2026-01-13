using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.ItemRepository;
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
    public class ItemRepository : IItemRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public ItemRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        #region Item Master CRUD Functions
        public async Task Add(ItemAggregate items)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("ItemCode", items.ItemCode);
                    dynamicParams.Add("ItemName", items.ItemName);
                    dynamicParams.Add("CategoryId", items.CategoryId);
                    dynamicParams.Add("SubCategoryId", items.SubCategoryId);
                    dynamicParams.Add("ItemStock", items.ItemStock);
                    dynamicParams.Add("PerUnitPrice", items.PerUnitPrice);
                    dynamicParams.Add("CreatedBy", items.CreatedBy);
                    dynamicParams.Add("OpeningStock", items.OpeningStock);
                    dynamicParams.Add("IsFranchiseeEligible", items.IsFranchiseeEligible);
                    dynamicParams.Add("LedgerId", items.LedgerId);
                    dynamicParams.Add("IsCapitalItem", items.IsCapitalItem);
                    dynamicParams.Add("IsExpenseItem", items.IsExpenseItem);
                    dynamicParams.Add("IsUACRequired", items.IsUACRequired);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));

                    await connection.ExecuteAsync(SqlConstants.Item.SP_ItemMaster, dynamicParams, commandType: CommandType.StoredProcedure);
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
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Item.SP_ItemMaster, new { mode = nameof(SqlMode.Select), Id = id }, commandType: CommandType.StoredProcedure);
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
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Item.SP_ItemMaster, new { mode = nameof(SqlMode.All) }, commandType: CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetPagedItemList(int displayStart, int displayLength, int sortCol, string sortDir, string search)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var items = await connection.QueryAsync<dynamic>(SqlConstants.Item.SP_ItemMaster,
                                    new
                                    {
                                        mode = "paging",
                                        DisplayLength = displayLength,
                                        DisplayStart = displayStart,
                                        SortCol = sortCol,
                                        SortDir = sortDir,
                                        Search = search

                                    }, commandType: CommandType.StoredProcedure);
                    return items;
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
                    await connection.ExecuteAsync(SqlConstants.Item.SP_ItemMaster, new { mode = nameof(SqlMode.Delete), Id = id }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Update(ItemAggregate items)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                var dynamicParams = new DynamicParameters();
                dynamicParams.Add("ItemCode", items.ItemCode);
                dynamicParams.Add("ItemName", items.ItemName);
                dynamicParams.Add("CategoryId", items.CategoryId);
                dynamicParams.Add("SubCategoryId", items.SubCategoryId);
                dynamicParams.Add("ItemStock", items.ItemStock);
                dynamicParams.Add("ModifiedBy", items.ModifiedBy);
                dynamicParams.Add("IsActive", items.IsActive);
                dynamicParams.Add("Id", items.Id);
                dynamicParams.Add("PerUnitPrice", items.PerUnitPrice);
                dynamicParams.Add("OpeningStock", items.OpeningStock);
                dynamicParams.Add("IsFranchiseeEligible", items.IsFranchiseeEligible);
                dynamicParams.Add("LedgerId", items.LedgerId);
                dynamicParams.Add("IsCapitalItem", items.IsCapitalItem);
                dynamicParams.Add("IsExpenseItem", items.IsExpenseItem);
                dynamicParams.Add("IsUACRequired", items.IsUACRequired);
                dynamicParams.Add("mode", nameof(SqlMode.Update));

                await connection.ExecuteAsync(SqlConstants.Item.SP_ItemMaster, dynamicParams, commandType: CommandType.StoredProcedure);
            }
        }

        #endregion Item Master CRUD Functions

        #region Designation Item mapping Functions
        public async Task AddDesignationItemMapping(DesignationRoleItemAggregate model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("DesignationId", model.DesignationId);
                    dynamicParams.Add("DesignationRoleId", model.DesignationRoleId);
                    dynamicParams.Add("Location", model.Location);
                    dynamicParams.Add("CategoryId", model.CategoryId);
                    dynamicParams.Add("SubCategoryId", model.SubCategoryId);
                    dynamicParams.Add("ItemIds", model.ItemIds);
                    dynamicParams.Add("CreatedBy", model.CreatedBy);
                    dynamicParams.Add("IsActive", model.IsActive);
                    dynamicParams.Add("mode", nameof(SqlMode.Insert));
                    await connection.ExecuteAsync(SqlConstants.Item.SP_DesignationRoleMappingMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateDesignationItemMapping(DesignationRoleItemAggregate model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("Id", model.Id);
                    dynamicParams.Add("DesignationId", model.DesignationId);
                    dynamicParams.Add("DesignationRoleId", model.DesignationRoleId);
                    dynamicParams.Add("Location", model.Location);
                    dynamicParams.Add("CategoryId", model.CategoryId);
                    dynamicParams.Add("SubCategoryId", model.SubCategoryId);
                    dynamicParams.Add("ItemIds", model.ItemIds);
                    dynamicParams.Add("IsActive", model.IsActive);
                    dynamicParams.Add("ModifiedBy", model.ModifiedBy);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));
                    await connection.ExecuteAsync(SqlConstants.Item.SP_DesignationRoleMappingMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetDesignationItem(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Item.SP_DesignationRoleMappingMaster,
                        new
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

        public async Task<IEnumerable<dynamic>> GetAllDesignationItemList()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Item.SP_DesignationRoleMappingMaster,
                        new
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

        public async Task<dynamic> PagingItem(Pagination pagination)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {

                    var quotation = await connection.QueryMultipleAsync(SqlConstants.Item.SP_ItemMaster,
                                    new
                                    {
                                        FinancialYear = pagination.FinancialYear,
                                        //BranchId = pagination.LoginBranchId,
                                        SearchText = pagination.SearchText,
                                        SortDirection = pagination.SortDirection,
                                        SortProperty = pagination.SortProperty,
                                        CurrentPage = pagination.CurrentPage,
                                        PerPage = pagination.PerPage,
                                        Mode = "paging",
                                        CreatedBy = pagination.CreatedBy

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

        #endregion Designation Item mapping Functions
    }
}
