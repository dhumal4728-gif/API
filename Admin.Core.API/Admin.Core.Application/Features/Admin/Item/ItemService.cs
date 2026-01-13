using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Item;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.ItemRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Item
{
    public class ItemService
    {
        private readonly IItemRepository _itemRepository;
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;
        private readonly IMapper _mapper;

        public ItemService(IItemRepository itemRepository, ILog log, IMapper mapper, IDbConnectionString dbConnectionString)
        {
            _itemRepository = itemRepository;
            _dbConnectionString = dbConnectionString;
            _log = log;
            _mapper = mapper;
        }

        public async Task<CommandResult> GetItemAssetCode(int branchId, int categoryId, int subCategoryId, int itemId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("CategoryId", categoryId);
                    param.Add("SubCategoryId", subCategoryId);
                    param.Add("Id", itemId);
                    param.Add("BranchId", branchId);
                    param.Add("mode", "itemAssetCodes");

                    var assetCodes = await connection.QueryAsync(SqlConstants.Item.SP_ItemMaster, param, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(assetCodes);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetItemsAssignedToBranch(int branchId, int categoryId, int subCategoryId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("CategoryId", categoryId);
                    param.Add("SubCategoryId", subCategoryId);
                    param.Add("BranchId", branchId);
                    param.Add("mode", "itemsAssignedToBranch");

                    var branchItems = await connection.QueryAsync(SqlConstants.Item.SP_ItemMaster, param, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(branchItems);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        //aman
        public async Task<CommandResult> AddDesignationItemMapping(CreateDesignationRoleItemModel model)
        {
            try
            {
                var result = _mapper.Map<DesignationRoleItemAggregate>(model);
                await _itemRepository.AddDesignationItemMapping(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> UpdateDesignationItemMapping(UpdateDesignationRoleItemModel model)
        {
            try
            {
                var result = _mapper.Map<DesignationRoleItemAggregate>(model);
                await _itemRepository.UpdateDesignationItemMapping(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetAllDesignationItemList()
        {
            try
            {
                var result = await _itemRepository.GetAllDesignationItemList();
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetItemLedgerList()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Item.SP_ItemMaster, new
                    {
                        mode = "itemLedgerList"
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(result);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetBranchPhysicalItemList(int branchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Item.SP_ItemMaster,
                        new
                        {
                            mode = "getPhysicalItemBranchList",
                            BranchId = branchId
                        }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(result);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }


        //aman

        public async Task<CommandResult> AddDesignationItemMapping(DesignationRoleItemModel model)
        {
            try
            {
                var result = _mapper.Map<DesignationRoleItemAggregate>(model);
                await _itemRepository.AddDesignationItemMapping(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

    }
}
